using System.IO;

namespace Automoyka.App.Infrastructure;

/// <summary>
/// Простейший журнал событий в файл (ТЗ 4.2.8). Пароли и персональные данные не записываются.
/// </summary>
public static class AppLog
{
    private static readonly object Gate = new();

    public static string LogDirectory =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                     "Automoyka", "logs");

    public static void Info(string message) => Write("INFO", message);

    public static void Error(string message, Exception? exception = null)
    {
        var text = exception is null
            ? message
            : $"{message}{Environment.NewLine}{exception}";

        Write("ERROR", text);
    }

    private static void Write(string level, string message)
    {
        try
        {
            Directory.CreateDirectory(LogDirectory);
            var path = Path.Combine(LogDirectory, $"app-{DateTime.Now:yyyy-MM-dd}.log");
            var line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [{level}] {message}{Environment.NewLine}";

            lock (Gate)
            {
                File.AppendAllText(path, line);
            }
        }
        catch
        {
            // Журнал не должен приводить к падению приложения.
        }
    }
}
