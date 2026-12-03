using System.Windows;
using System.Windows.Threading;
using Automoyka.App.Infrastructure;
using Automoyka.App.ViewModels;
using Automoyka.App.Views;
using Automoyka.Data.Context;
using Automoyka.Data.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Automoyka.App;

public partial class App : Application
{
    private ServiceProvider? _services;

    public static IServiceProvider Services { get; private set; } = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        DispatcherUnhandledException += OnDispatcherUnhandledException;

        var configuration = AppServices.BuildConfiguration();
        _services = AppServices.BuildServiceProvider(configuration);
        Services = _services;

        // Миграции и справочники выполняются до показа окон (ТЗ 4.1.10).
        if (!TryInitializeDatabase())
        {
            Shutdown();
            return;
        }

        var login = new LoginWindow(Services.GetRequiredService<LoginViewModel>());
        if (login.ShowDialog() != true)
        {
            Shutdown();
            return;
        }

        var main = new MainWindow(
            Services.GetRequiredService<MainViewModel>(),
            Services.GetRequiredService<IConfiguration>());
        MainWindow = main;
        main.Show();

        // После показа главного окна переключаем режим завершения
        // обратно на OnMainWindowClose (ТЗ 4.2.1: завершение сеанса по бездействию).
        ShutdownMode = ShutdownMode.OnMainWindowClose;
    }

    private bool TryInitializeDatabase()
    {
        try
        {
            var factory = _services!.GetRequiredService<IDbContextFactory<AutomoykaDbContext>>();
            using var context = factory.CreateDbContext();
            DbInitializer.Initialize(context);

            AppLog.Info("База данных готова к работе.");
            return true;
        }
        catch (Exception ex)
        {
            AppLog.Error("Ошибка инициализации базы данных", ex);

            MessageBox.Show(
                $"Не удалось подготовить базу данных.\n\n{ex.InnerException?.Message ?? ex.Message}\n\n" +
                "Проверьте, что сервер PostgreSQL запущен и строка подключения в appsettings.json верна.",
                "АС «Автомойка»",
                MessageBoxButton.OK,
                MessageBoxImage.Error);

            return false;
        }
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _services?.Dispose();
        base.OnExit(e);
    }

    private static void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        AppLog.Error("Необработанное исключение интерфейса", e.Exception);

        MessageBox.Show(
            $"Произошла непредвиденная ошибка:\n{e.Exception.Message}",
            "АС «Автомойка»",
            MessageBoxButton.OK,
            MessageBoxImage.Error);

        e.Handled = true;
    }
}
