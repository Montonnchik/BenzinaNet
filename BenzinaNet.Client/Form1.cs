using BenzinaNet.Client.Models;
using System.Net.Http.Json;
using System.Text.Json;

namespace BenzinaNet.Client;

public partial class LoginForm : Form
{
    private static readonly HttpClient Http = new();

    public LoginForm() => InitializeComponent();

    private async void btnLogin_Click(object sender, EventArgs e)
    {
        var login = txtLogin.Text.Trim();
        var password = txtPassword.Text;
        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
        {
            MessageBox.Show("Введите логин и пароль.", "Ошибка входа",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            btnLogin.Enabled = false;
            btnLogin.Text = "Вход...";
            using var response = await Http.PostAsJsonAsync(
                "https://localhost:7252/api/Auth/login",
                new { Login = login, Password = password });

            if (!response.IsSuccessStatusCode)
            {
                MessageBox.Show(response.StatusCode == System.Net.HttpStatusCode.Unauthorized
                    ? "Неверный логин или пароль, либо аккаунт заблокирован."
                    : $"Ошибка сервера: {(int)response.StatusCode}",
                    "Ошибка входа", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var user = await response.Content.ReadFromJsonAsync<LoginResponse>();
            if (user is null)
            {
                MessageBox.Show("Сервер вернул пустой ответ.");
                return;
            }

            Form? next = user.Role switch
            {
                "Driver" => new DriverForm(user.Token),
                "Employee" => new EmployeeForm(user),
                "Admin" => new AdminForm(user),
                _ => null
            };

            if (next is null)
            {
                MessageBox.Show($"Неизвестная роль пользователя: {user.Role}");
                return;
            }

            Hide();
            using (next) next.ShowDialog();
            Show();
            txtPassword.Clear();
        }
        catch (HttpRequestException ex)
        {
            MessageBox.Show("Не удалось подключиться к серверу. Убедитесь, что сервер запущен.\n" + ex.Message,
                "Ошибка соединения", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (JsonException ex)
        {
            MessageBox.Show("Не удалось обработать ответ сервера.\n" + ex.Message,
                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            btnLogin.Enabled = true;
            btnLogin.Text = "Войти";
        }
    }
}
