
using BenzinaNet.Client.Models;
using System.Net.Http.Json;

namespace BenzinaNet.Client {
    public partial class DriverForm : Form {
        private static readonly HttpClient _httpClient = new HttpClient();

        private ListBox lstGasStations = new ListBox();
        private Label lblTitle = new Label();
        private Label lblWelcome = new Label();
        private Label lblMapPlaceholder = new Label();
        private Button btnRefresh = new Button();

        public DriverForm() {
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
            lstGasStations.Anchor = AnchorStyles.Top |
                                    AnchorStyles.Bottom |
                                    AnchorStyles.Left;

            lblMapPlaceholder.Text =
                "Здесь будет Яндекс Карта\n\n" +
                "На ней появятся точки всех АЗС.\n" +
                "При нажатии на точку можно будет\n" +
                "посмотреть информацию о заправке.";

            lblMapPlaceholder.Font = new Font("Segoe UI", 14);
            lblMapPlaceholder.TextAlign = ContentAlignment.MiddleCenter;
            lblMapPlaceholder.BorderStyle = BorderStyle.FixedSingle;
            lblMapPlaceholder.Location = new Point(400, 115);
            lblMapPlaceholder.Size = new Size(650, 495);
            lblMapPlaceholder.Anchor = AnchorStyles.Top |
                                       AnchorStyles.Bottom |
                                       AnchorStyles.Left |
                                       AnchorStyles.Right;

            Controls.Add(lblTitle);
            Controls.Add(lblWelcome);
            Controls.Add(btnRefresh);
            Controls.Add(lstGasStations);
            Controls.Add(lblMapPlaceholder);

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

                var stations = await _httpClient
                    .GetFromJsonAsync<List<GasStationResponse>>(
                        "http://localhost:5166/api/GasStations");

                lstGasStations.Items.Clear();

                if (stations == null || stations.Count == 0) {
                    lstGasStations.Items.Add("Заправки не найдены.");
                    return;
                }

                foreach (var station in stations) {
                    lstGasStations.Items.Add(
                        $"{station.Name} — {station.Address}");
                }
            }
            catch (HttpRequestException) {
                MessageBox.Show(
                    "Не удалось получить список заправок. " +
                    "Проверьте, запущен ли сервер.",
                    "Ошибка соединения",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally {
                btnRefresh.Enabled = true;
                btnRefresh.Text = "Обновить";
            }
        }
    }
}
