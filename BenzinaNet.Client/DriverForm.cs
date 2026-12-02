
using BenzinaNet.Client.Models;
using System.Net.Http.Json;

namespace BenzinaNet.Client {
    public partial class DriverForm : Form {
        private static readonly HttpClient _httpClient = new HttpClient();

        private ListBox lstGasStations = new ListBox();
        private Label lblTitle = new Label();
        private Label lblWelcome = new Label();
        private GasStationMapControl mapControl = null!;
        private Button btnRefresh = new Button();

        private readonly string _token;
        private List<GasStationResponse> _stations = new();

        public DriverForm(string token) {
            _token = token;

            InitializeComponent();
            InitializeInterface();
        }

        private void InitializeInterface() {
            Text = "Бензина нет — Кабинет водителя";
            Width = 1100;
            Height = 700;
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(850, 550);

            lblTitle.Text = "БЕНЗИНА НЕТ";
            lblTitle.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            lblTitle.Location = new Point(25, 20);
            lblTitle.AutoSize = true;

            lblWelcome.Text = "Карта и информация о заправках";
            lblWelcome.Font = new Font("Segoe UI", 11);
            lblWelcome.Location = new Point(28, 65);
            lblWelcome.AutoSize = true;

            btnRefresh.Text = "Обновить";
            btnRefresh.Location = new Point(25, 115);
            btnRefresh.Size = new Size(150, 38);
            btnRefresh.Click += btnRefresh_Click;

            lstGasStations.Location = new Point(25, 170);
            lstGasStations.Size = new Size(350, 440);
            lstGasStations.Font = new Font("Segoe UI", 10);
            lstGasStations.HorizontalScrollbar = true;
            lstGasStations.HorizontalExtent = 700;
            lstGasStations.Anchor = AnchorStyles.Top |
                                    AnchorStyles.Bottom |
                                    AnchorStyles.Left;
            mapControl = new GasStationMapControl();
            mapControl.Location = new Point(400, 115);
            mapControl.Size = new Size(650, 495);
            mapControl.Anchor = AnchorStyles.Top |
                                AnchorStyles.Bottom |
                                AnchorStyles.Left |
                                AnchorStyles.Right;

            mapControl.StationSelected += id =>
            {
                var index = _stations.FindIndex(station => station.Id == id);
                if (index >= 0)
                    lstGasStations.SelectedIndex = index;
            };

            lstGasStations.SelectedIndexChanged += (_, _) =>
            {
                var index = lstGasStations.SelectedIndex;
                if (index >= 0 && index < _stations.Count)
                    _ = ShowStationDetailsAsync(_stations[index].Id);
            };

            mapControl.ErrorOccurred += message =>
            {
                MessageBox.Show(
                    message,
                    "Ошибка карты",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            };

            Controls.Add(lblTitle);
            Controls.Add(lblWelcome);
            Controls.Add(btnRefresh);
            Controls.Add(lstGasStations);
            Controls.Add(mapControl);

            Load += DriverForm_Load;
        }

        private async void DriverForm_Load(object? sender, EventArgs e) {
            await LoadGasStations();
        }

        private async void btnRefresh_Click(object? sender, EventArgs e) {
            await LoadGasStations();
        }

        private async Task LoadGasStations() {
            try {
                btnRefresh.Enabled = false;
                btnRefresh.Text = "Загрузка...";

                // Создаём запрос к API.
                using var request = new HttpRequestMessage(
                    HttpMethod.Get,
                    "https://localhost:7252/api/GasStations"
                );

                // Передаём JWT-токен для авторизации.
                request.Headers.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue(
                        "Bearer",
                        _token
                    );

                // Отправляем запрос серверу.
                using var response = await _httpClient.SendAsync(request);

                response.EnsureSuccessStatusCode();

                // Получаем список АЗС из ответа сервера.
                var stations = await response.Content
                    .ReadFromJsonAsync<List<GasStationResponse>>();

                _stations = stations ?? new List<GasStationResponse>();
                lstGasStations.Items.Clear();

                if (_stations.Count == 0) {
                    lstGasStations.Items.Add("Заправки не найдены.");
                    mapControl.SetStations(
                        Enumerable.Empty<GasStationResponse>()
                    );
                    return;
                }

                foreach (var station in _stations) {
                    lstGasStations.Items.Add(
                        $"{station.Name} — {station.Address}"
                    );
                }

                // Передаём полученные АЗС на карту.
                mapControl.SetStations(_stations);
            }
            catch (HttpRequestException ex) {
                MessageBox.Show(
                    "Не удалось получить список заправок.\n\n" +
                    "Причина: " + ex.Message +
                    "\n\nДополнительно: " + ex.InnerException?.Message,
                    "Ошибка соединения",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally {
                btnRefresh.Enabled = true;
                btnRefresh.Text = "Обновить";
            }
        }

        private async Task ShowStationDetailsAsync(int stationId)
        {
            try
            {
                using var fuelsRequest = new HttpRequestMessage(
                    HttpMethod.Get,
                    $"https://localhost:7252/api/Fuels/station/{stationId}");
                fuelsRequest.Headers.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _token);

                using var queueRequest = new HttpRequestMessage(
                    HttpMethod.Get,
                    $"https://localhost:7252/api/Queues/station/{stationId}");
                queueRequest.Headers.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _token);

                using var fuelsResponse = await _httpClient.SendAsync(fuelsRequest);
                fuelsResponse.EnsureSuccessStatusCode();
                var fuels = await fuelsResponse.Content.ReadFromJsonAsync<List<FuelInfo>>()
                    ?? new List<FuelInfo>();

                using var queueResponse = await _httpClient.SendAsync(queueRequest);
                string queueText;
                if (queueResponse.IsSuccessStatusCode)
                {
                    var queue = await queueResponse.Content.ReadFromJsonAsync<QueueInfo>();
                    queueText = queue is null
                        ? "Очередь: нет данных"
                        : $"Очередь: {queue.CarsCount} авто, ожидание {queue.WaitingTimeMinutes} мин.";
                }
                else if (queueResponse.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    queueText = "Очередь: данные пока не добавлены";
                }
                else
                {
                    queueResponse.EnsureSuccessStatusCode();
                    queueText = "Очередь: нет данных";
                }

                var station = _stations.FirstOrDefault(item => item.Id == stationId);
                var fuelText = fuels.Count == 0
                    ? "Данные о топливе пока не добавлены"
                    : string.Join(Environment.NewLine, fuels.Select(fuel =>
                        $"{fuel.FuelType}: {fuel.Price:0.00} ₸, остаток {fuel.AvailableLiters:0.##} л"));

                MessageBox.Show(
                    $"{station?.Name ?? $"АЗС №{stationId}"}\n{station?.Address ?? string.Empty}\n\n{fuelText}\n\n{queueText}",
                    "Информация об АЗС",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось загрузить сведения об АЗС.\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private sealed class FuelInfo
        {
            public string FuelType { get; set; } = string.Empty;
            public decimal Price { get; set; }
            public decimal AvailableLiters { get; set; }
        }

        private sealed class QueueInfo
        {
            public int CarsCount { get; set; }
            public int WaitingTimeMinutes { get; set; }
        }
    }
}
