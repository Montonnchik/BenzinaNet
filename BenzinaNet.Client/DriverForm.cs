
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
                MessageBox.Show(
                    $"Выбрана АЗС с ID: {id}",
                    "Выбор заправки",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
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

                lstGasStations.Items.Clear();

                if (stations == null || stations.Count == 0) {
                    lstGasStations.Items.Add("Заправки не найдены.");
                    mapControl.SetStations(
                        Enumerable.Empty<GasStationResponse>()
                    );
                    return;
                }

                foreach (var station in stations) {
                    lstGasStations.Items.Add(
                        $"{station.Name} — {station.Address}"
                    );
                }

                // Передаём полученные АЗС на карту.
                mapControl.SetStations(stations);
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
    }
}
