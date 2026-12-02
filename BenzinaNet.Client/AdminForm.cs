using BenzinaNet.Client.Models;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace BenzinaNet.Client;

public sealed class AdminForm : Form
{
    private const string Api = "https://localhost:7252/api/";
    private readonly HttpClient _http = new();
    private readonly DataGridView _usersGrid = MakeGrid();
    private readonly DataGridView _stationsGrid = MakeGrid();
    private readonly Label _status = new() { AutoSize = true };

    public AdminForm(LoginResponse user)
    {
        Text = $"Панель администратора — {user.FullName ?? user.Login}";
        Width = 1100; Height = 700; StartPosition = FormStartPosition.CenterScreen;
        if (!string.IsNullOrWhiteSpace(user.Token))
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", user.Token);

        var tabs = new TabControl { Dock = DockStyle.Fill };
        var usersTab = new TabPage("Пользователи");
        var stationsTab = new TabPage("АЗС");
        usersTab.Controls.Add(BuildUsersPanel());
        stationsTab.Controls.Add(BuildStationsPanel());
        tabs.TabPages.Add(usersTab); tabs.TabPages.Add(stationsTab);
        Controls.Add(tabs);
        var statusPanel = new Panel { Dock = DockStyle.Bottom, Height = 32, Padding = new Padding(8) };
        statusPanel.Controls.Add(_status); Controls.Add(statusPanel);
        Shown += async (_, _) => { await LoadUsersAsync(); await LoadStationsAsync(); };
    }

    private static DataGridView MakeGrid() => new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, AutoGenerateColumns = true,
        AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };

    private Control BuildUsersPanel()
    {
        var panel = new Panel { Dock = DockStyle.Fill };
        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8) };
        var add = new Button { Text = "Добавить", AutoSize = true };
        var edit = new Button { Text = "Изменить", AutoSize = true };
        var toggle = new Button { Text = "Блокировать / разблокировать", AutoSize = true };
        var reload = new Button { Text = "Обновить", AutoSize = true };
        add.Click += async (_, _) => await AddUserAsync();
        edit.Click += async (_, _) => await EditUserAsync();
        toggle.Click += async (_, _) => await ToggleUserAsync();
        reload.Click += async (_, _) => await LoadUsersAsync();
        bar.Controls.AddRange([add, edit, toggle, reload]);
        panel.Controls.Add(_usersGrid); panel.Controls.Add(bar); return panel;
    }

    private Control BuildStationsPanel()
    {
        var panel = new Panel { Dock = DockStyle.Fill };
        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8) };
        var add = new Button { Text = "Добавить АЗС", AutoSize = true };
        var edit = new Button { Text = "Изменить выбранную", AutoSize = true };
        var reload = new Button { Text = "Обновить", AutoSize = true };
        add.Click += async (_, _) => await AddStationAsync();
        edit.Click += async (_, _) => await EditStationAsync();
        reload.Click += async (_, _) => await LoadStationsAsync();
        bar.Controls.AddRange([add, edit, reload]);
        panel.Controls.Add(_stationsGrid); panel.Controls.Add(bar); return panel;
    }

    private async Task LoadUsersAsync()
    {
        try { _usersGrid.DataSource = await _http.GetFromJsonAsync<List<UserDto>>(Api + "Users") ?? []; _status.Text = "Список пользователей обновлён."; }
        catch (Exception ex) { _status.Text = "Ошибка загрузки пользователей: " + ex.Message; }
    }

    private async Task LoadStationsAsync()
    {
        try { _stationsGrid.DataSource = await _http.GetFromJsonAsync<List<StationDto>>(Api + "GasStations/admin/all") ?? []; _status.Text = "Полный список АЗС обновлён."; }
        catch (Exception ex) { _status.Text = "Ошибка загрузки АЗС: " + ex.Message; }
    }

    private async Task AddUserAsync()
    {
        using var dialog = new UserEditor();
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            using var response = await _http.PostAsJsonAsync(Api + "Users", dialog.CreateRequest());
            response.EnsureSuccessStatusCode();
            _status.Text = "Пользователь создан.";
            await LoadUsersAsync();
        }
        catch (Exception ex) { _status.Text = "Не удалось создать пользователя: " + ex.Message; }
    }

    private async Task EditUserAsync()
    {
        if (_usersGrid.CurrentRow?.DataBoundItem is not UserDto user) { _status.Text = "Выберите пользователя."; return; }
        using var dialog = new UserEditor(user);
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            using var response = await _http.PutAsJsonAsync(Api + $"Users/{user.Id}", dialog.UpdateRequest());
            response.EnsureSuccessStatusCode();
            _status.Text = "Данные пользователя изменены.";
            await LoadUsersAsync();
        }
        catch (Exception ex) { _status.Text = "Не удалось изменить пользователя: " + ex.Message; }
    }

    private async Task ToggleUserAsync()
    {
        if (_usersGrid.CurrentRow?.DataBoundItem is not UserDto user) { _status.Text = "Выберите пользователя."; return; }
        var active = !user.IsActive;
        if (MessageBox.Show(active ? "Разблокировать пользователя?" : "Заблокировать пользователя?",
            "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try
        {
            using var response = await _http.PatchAsJsonAsync(Api + $"Users/{user.Id}/status", new { IsActive = active });
            response.EnsureSuccessStatusCode();
            _status.Text = active ? "Пользователь разблокирован." : "Пользователь заблокирован.";
            await LoadUsersAsync();
        }
        catch (Exception ex) { _status.Text = "Не удалось изменить статус: " + ex.Message; }
    }

    private async Task AddStationAsync()
    {
        using var dialog = new StationEditor();
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            using var response = await _http.PostAsJsonAsync(Api + "GasStations", dialog.Request());
            response.EnsureSuccessStatusCode();
            _status.Text = "АЗС создана.";
            await LoadStationsAsync();
        }
        catch (Exception ex) { _status.Text = "Не удалось создать АЗС: " + ex.Message; }
    }

    private async Task EditStationAsync()
    {
        if (_stationsGrid.CurrentRow?.DataBoundItem is not StationDto station) { _status.Text = "Выберите АЗС."; return; }
        using var dialog = new StationEditor(station);
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            using var response = await _http.PutAsJsonAsync(Api + $"GasStations/{station.Id}", dialog.Request());
            response.EnsureSuccessStatusCode();
            _status.Text = "Данные АЗС обновлены.";
            await LoadStationsAsync();
        }
        catch (Exception ex) { _status.Text = "Не удалось изменить АЗС: " + ex.Message; }
    }

    private sealed class UserDto { public int Id { get; set; } public string Login { get; set; } = ""; public string? FullName { get; set; } public string Role { get; set; } = ""; public int? GasStationId { get; set; } public bool IsActive { get; set; } }
    private sealed class StationDto { public int Id { get; set; } public string Name { get; set; } = ""; public string Address { get; set; } = ""; public double Latitude { get; set; } public double Longitude { get; set; } public bool IsActive { get; set; } }

    private sealed class UserEditor : Form
    {
        private readonly TextBox login = new() { Width = 220 };
        private readonly TextBox password = new() { Width = 220, UseSystemPasswordChar = true };
        private readonly TextBox fullName = new() { Width = 220 };
        private readonly ComboBox role = new() { Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly NumericUpDown station = new() { Minimum = 1, Maximum = 1000000, Width = 220 };
        public UserEditor(UserDto? user = null)
        {
            Text = user is null ? "Новый пользователь" : "Изменение пользователя";
            FormBorderStyle = FormBorderStyle.FixedDialog; StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false; MinimizeBox = false; Width = 390; Height = user is null ? 350 : 320;
            role.Items.AddRange(["Driver", "Employee", "Admin"]);
            login.Text = user?.Login ?? ""; login.Enabled = user is null;
            fullName.Text = user?.FullName ?? ""; role.SelectedItem = user?.Role ?? "Driver";
            station.Value = Math.Max(1, user?.GasStationId ?? 1);
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 2, RowCount = 6 };
            AddRow(layout, "Логин", login); if (user is null) AddRow(layout, "Пароль (от 8 символов)", password);
            AddRow(layout, "ФИО", fullName); AddRow(layout, "Роль", role); AddRow(layout, "ID АЗС (для Employee)", station);
            var buttons = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Fill };
            var ok = new Button { Text = "Сохранить", DialogResult = DialogResult.OK };
            var cancel = new Button { Text = "Отмена", DialogResult = DialogResult.Cancel };
            ok.Click += (_, e) => { if (string.IsNullOrWhiteSpace(login.Text) || role.SelectedItem is null ||
                (user is null && password.Text.Length < 8) || (role.Text == "Employee" && station.Value < 1))
                { MessageBox.Show("Проверьте логин, роль, пароль (минимум 8 символов) и ID АЗС."); DialogResult = DialogResult.None; } };
            buttons.Controls.AddRange([ok, cancel]); layout.Controls.Add(buttons, 0, layout.RowCount); layout.SetColumnSpan(buttons, 2);
            Controls.Add(layout); AcceptButton = ok; CancelButton = cancel;
        }
        private static void AddRow(TableLayoutPanel p, string label, Control c) { int r = p.RowCount++; p.RowStyles.Add(new RowStyle(SizeType.AutoSize)); p.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left }, 0, r); p.Controls.Add(c, 1, r); }
        public object CreateRequest() => new { Login = login.Text.Trim(), Password = password.Text, FullName = fullName.Text.Trim(), Role = role.Text, GasStationId = role.Text == "Employee" ? (int?)station.Value : null };
        public object UpdateRequest() => new { FullName = fullName.Text.Trim(), Role = role.Text, GasStationId = role.Text == "Employee" ? (int?)station.Value : null };
    }

    private sealed class StationEditor : Form
    {
        private readonly TextBox name = new() { Width = 250 };
        private readonly TextBox address = new() { Width = 250 };
        private readonly NumericUpDown lat = new() { DecimalPlaces = 6, Minimum = -90, Maximum = 90, Width = 250 };
        private readonly NumericUpDown lon = new() { DecimalPlaces = 6, Minimum = -180, Maximum = 180, Width = 250 };
        private readonly CheckBox active = new() { Text = "Активна", Checked = true, AutoSize = true };
        public StationEditor(StationDto? station = null)
        {
            Text = station is null ? "Новая АЗС" : "Изменение АЗС";
            FormBorderStyle = FormBorderStyle.FixedDialog; StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false; MinimizeBox = false; Width = 440; Height = 330;
            name.Text = station?.Name ?? ""; address.Text = station?.Address ?? "";
            lat.Value = (decimal)Math.Clamp(station?.Latitude ?? 0, -90, 90);
            lon.Value = (decimal)Math.Clamp(station?.Longitude ?? 0, -180, 180);
            active.Checked = station?.IsActive ?? true;
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 2 };
            Add("Название", name); Add("Адрес", address); Add("Широта", lat); Add("Долгота", lon); Add("Статус", active);
            var buttons = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Fill };
            var ok = new Button { Text = "Сохранить", DialogResult = DialogResult.OK };
            var cancel = new Button { Text = "Отмена", DialogResult = DialogResult.Cancel };
            ok.Click += (_, _) => { if (string.IsNullOrWhiteSpace(name.Text) || string.IsNullOrWhiteSpace(address.Text)) { MessageBox.Show("Название и адрес обязательны."); DialogResult = DialogResult.None; } };
            buttons.Controls.AddRange([ok, cancel]); layout.Controls.Add(buttons, 0, layout.RowCount); layout.SetColumnSpan(buttons, 2);
            Controls.Add(layout); AcceptButton = ok; CancelButton = cancel;
            void Add(string caption, Control control) { int row = layout.RowCount++; layout.RowStyles.Add(new RowStyle(SizeType.AutoSize)); layout.Controls.Add(new Label { Text = caption, AutoSize = true, Anchor = AnchorStyles.Left }, 0, row); layout.Controls.Add(control, 1, row); }
        }
        public object Request() => new { Name = name.Text.Trim(), Address = address.Text.Trim(), Latitude = (double)lat.Value, Longitude = (double)lon.Value, IsActive = active.Checked };
    }
}
