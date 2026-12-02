namespace BenzinaNet.Client;

internal static class Program
{
    /// <summary>
    /// Главная точка входа для приложения.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // Для настройки конфигурации приложения, например, установки параметров высокого DPI или шрифта по умолчанию,
        // см. https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();
        Application.Run(new LoginForm());
    }
}