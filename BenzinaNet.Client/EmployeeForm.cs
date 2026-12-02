using BenzinaNet.Client.Models;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace BenzinaNet.Client;

public sealed class EmployeeForm : Form
{
    private const string Api = "https://localhost:7252/api/";
    private readonly LoginResponse _user;
    private readonly HttpClient _http = new();
    private readonly DataGridView _fuelGrid = Grid();
    private readonly NumericUpDown _cars = new() { Minimum = 0, Maximum = 10000, Width = 100 };
    private readonly NumericUpDown _wait = new() { Minimum = 0, Maximum = 10000, Width = 100 };
    private readonly Label _stationLabel = new() { AutoSize = true };
    private readonly Label _status = new() { AutoSize = true };
    private QueueDto? _queue;

    public EmployeeForm(LoginResponse user)
    {
        _user = user;
        Text = "Кабинет сотрудника";
        Width = 1000; Height = 650; StartPosition = FormStartPosition.CenterScreen;
        if (!string.IsNullOrWhiteSpace(user.Token))
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", user.Token);

        var refresh = new Button { Text = "Обновить", AutoSize = true };
        var saveFuel = new Button { Text = "Сохранить выбранное топливо", AutoSize = true };
        var saveQueue = new Button { Text = "Сохранить очередь", AutoSize = true };
        refresh.Click += async (_, _) => await LoadAsync();
        saveFuel.Click += async (_, _) => await SaveFuelAsync();
        saveQueue.Click += async (_, _) => await SaveQueueAsync();

        var header = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(10) };
        header.Controls.AddRange([new Label { Text = $"Сотрудник: {user.FullName ?? user.Login}", AutoSize = true }, _stationLabel, refresh]);
        var footer = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true, Padding = new Padding(10) };
        footer.Controls.AddRange([new Label { Text = "Автомобилей:", AutoSize = true }, _cars,
            new Label { Text = "Ожидание (мин):", AutoSize = true }, _wait, saveQueue, saveFuel, _status]);
        Controls.Add(_fuelGrid); Controls.Add(footer); Controls.Add(header);
        Shown += async (_, _) => await LoadAsync();
    }

    private static DataGridView Grid() => new()
    {
        Dock = DockStyle.Fill, AutoGenerateColumns = true, ReadOnly = false,
        AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };

    private async Task LoadAsync()
    {
        if (_user.GasStationId is not int stationId) { _status.Text = "К учётной записи не привязана АЗС."; return; }
        try
        {
            var station = await _http.GetFromJsonAsync<GasStationDto>(Api + $"GasStations/{stationId}");
            _stationLabel.Text = station is null ? $"АЗС №{stationId}" : $"АЗС: {station.Name} ({station.Address})";
            _fuelGrid.DataSource = await _http.GetFromJsonAsync<List<FuelDto>>(Api + $"Fuels/station/{stationId}") ?? [];
            ConfigureFuelGrid();

            using var response = await _http.GetAsync(Api + $"Queues/station/{stationId}");
            if (response.IsSuccessStatusCode)
            {
                _queue = await response.Content.ReadFromJsonAsync<QueueDto>();
                if (_queue is not null)
                {
                    _cars.Value = Math.Clamp(_queue.CarsCount, (int)_cars.Minimum, (int)_cars.Maximum);
                    _wait.Value = Math.Clamp(_queue.WaitingTimeMinutes, (int)_wait.Minimum, (int)_wait.Maximum);
                }
                _status.Text = "Данные загружены.";
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                _queue = null;
                _cars.Value = 0;
                _wait.Value = 0;
                _status.Text = "Запись очереди ещё не создана. Нажмите «Сохранить очередь», чтобы создать её.";
            }
            else
            {
                response.EnsureSuccessStatusCode();
            }
        }
        catch (Exception ex) { _status.Text = "Ошибка загрузки: " + ex.Message; }
    }

    private void ConfigureFuelGrid()
    {
        foreach (var columnName in new[] { "Id", "GasStationId", "FuelType", "UpdatedAt" })
        {
            if (_fuelGrid.Columns.Contains(columnName))
                _fuelGrid.Columns[columnName].ReadOnly = true;
        }
        if (_fuelGrid.Columns.Contains("Price"))
            _fuelGrid.Columns["Price"].HeaderText = "Цена";
        if (_fuelGrid.Columns.Contains("AvailableLiters"))
            _fuelGrid.Columns["AvailableLiters"].HeaderText = "Остаток, л";
        if (_fuelGrid.Columns.Contains("FuelType"))
            _fuelGrid.Columns["FuelType"].HeaderText = "Вид топлива";
    }

    private async Task SaveFuelAsync()
    {
        if (_fuelGrid.CurrentRow?.DataBoundItem is not FuelDto fuel) { _status.Text = "Выберите строку топлива."; return; }
        try
        {
            using var response = await _http.PutAsJsonAsync(Api + $"Fuels/{fuel.Id}",
                new { fuel.Id, fuel.GasStationId, fuel.FuelType, fuel.Price, fuel.AvailableLiters });
            response.EnsureSuccessStatusCode();
            _status.Text = "Данные топлива сохранены.";
            await LoadAsync();
        }
        catch (Exception ex) { _status.Text = "Не удалось сохранить топливо: " + ex.Message; }
    }

    private async Task SaveQueueAsync()
    {
        if (_user.GasStationId is not int stationId)
        {
            _status.Text = "К учётной записи не привязана АЗС.";
            return;
        }
        try
        {
            HttpResponseMessage response;
            if (_queue is null)
            {
                response = await _http.PostAsJsonAsync(Api + "Queues",
                    new { GasStationId = stationId, CarsCount = (int)_cars.Value, WaitingTimeMinutes = (int)_wait.Value });
            }
            else
            {
                response = await _http.PutAsJsonAsync(Api + $"Queues/{_queue.Id}",
                    new { _queue.Id, _queue.GasStationId, CarsCount = (int)_cars.Value, WaitingTimeMinutes = (int)_wait.Value });
            }

            using (response)
                response.EnsureSuccessStatusCode();

            _status.Text = _queue is null ? "Запись очереди создана." : "Очередь обновлена.";
            await LoadAsync();
        }
        catch (Exception ex) { _status.Text = "Не удалось сохранить очередь: " + ex.Message; }
    }

    private sealed class FuelDto { public int Id { get; set; } public int GasStationId { get; set; } public string FuelType { get; set; } = ""; public decimal Price { get; set; } public decimal AvailableLiters { get; set; } public DateTime UpdatedAt { get; set; } }
    private sealed class QueueDto { public int Id { get; set; } public int GasStationId { get; set; } public int CarsCount { get; set; } public int WaitingTimeMinutes { get; set; } }
    private sealed class GasStationDto { public int Id { get; set; } public string Name { get; set; } = ""; public string Address { get; set; } = ""; }
}
