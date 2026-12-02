
using BenzinaNet.Client.Models;
using System.Net.Http.Json;
using System.Text.Json;

namespace BenzinaNet.Client {
    public partial class LoginForm : Form {
        private static readonly HttpClient _httpClient = new HttpClient();

        public LoginForm() {
            InitializeComponent();
        }

        private async void btnLogin_Click(object sender, EventArgs e) {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrWhiteSpace(password)) {
                MessageBox.Show(
                    "Введите логин и пароль.",
                    "Ошибка входа",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            try {
                btnLogin.Enabled = false;
                btnLogin.Text = "Вход...";

                var request = new
                {
                    Login = login,
                    Password = password
                };

                HttpResponseMessage response = await _httpClient.PostAsJsonAsync(
                    "http://localhost:5166/api/Auth/login",
                    request
                );

                if (response.IsSuccessStatusCode) {
                    LoginResponse? user = await response.Content
                        .ReadFromJsonAsync<LoginResponse>();

                    if (user == null) {
                        MessageBox.Show("Сервер вернул пустой ответ.");
                        return;
                    }

                    if (user.Role == "Driver") {
                        Hide();

                        using (DriverForm driverForm = new DriverForm(user.Token)) {
                            driverForm.ShowDialog();
                        }
                        Show();
                    }
                    else {
                        MessageBox.Show(
                            $"Добро пожаловать, {user.FullName ?? user.Login}!\n" +
                            $"Ваша роль: {user.Role}\n\n" +
                            "Интерфейс для этой роли пока находится в разработке.",
                            "Вход выполнен",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                    }
                }
            
                else if ((int)response.StatusCode == 401) {
                    MessageBox.Show(
                        "Неверный логин или пароль, либо аккаунт заблокирован.",
                        "Ошибка входа",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
                else {
                    MessageBox.Show(
                        $"Ошибка сервера: {(int)response.StatusCode}",
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
            catch (HttpRequestException) {
                MessageBox.Show(
                    "Не удалось подключиться к серверу. Убедитесь, что сервер запущен.",
                    "Ошибка соединения",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            catch (JsonException) {
                MessageBox.Show(
                    "Не удалось обработать ответ сервера.",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally {
                btnLogin.Enabled = true;
                btnLogin.Text = "Войти";
            }
        }
    }
}
