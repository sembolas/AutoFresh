using System.Windows;
using System.Windows.Input;
using Automoyka.App.Infrastructure;
using Automoyka.App.ViewModels;
using Microsoft.Extensions.Configuration;

namespace Automoyka.App.Views;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;
    private readonly IdleSessionMonitor _idleMonitor;

    public MainWindow(MainViewModel viewModel, IConfiguration configuration)
    {
        InitializeComponent();
        DataContext = _viewModel = viewModel;

        // Завершение сеанса по бездействию (ТЗ 4.2.1).
        var minutes = configuration.GetValue("Session:IdleTimeoutMinutes", 15);
        _idleMonitor = new IdleSessionMonitor(TimeSpan.FromMinutes(Math.Max(1, minutes)));
        _idleMonitor.IdleElapsed += OnIdleElapsed;

        // Выход из сеанса (кнопка «Выйти» или таймаут) закрывает окно.
        _viewModel.SignOutRequested += Close;

        Loaded += (_, _) => _idleMonitor.Start();
        Closed += (_, _) => _idleMonitor.Dispose();

        // Любая активность пользователя сбрасывает таймер простоя.
        AddHandler(MouseDownEvent, new MouseButtonEventHandler(OnActivity), true);
        AddHandler(KeyDownEvent, new KeyEventHandler(OnActivity), true);
        AddHandler(MouseMoveEvent, new MouseEventHandler(OnActivity), true);
        AddHandler(MouseWheelEvent, new MouseWheelEventHandler(OnActivity), true);
    }

    private void OnActivity(object sender, InputEventArgs e) => _idleMonitor.NotifyActivity();

    private void OnIdleElapsed()
    {
        _idleMonitor.Stop();

        AppLog.Info("Сеанс завершён: превышено время бездействия.");
        MessageBox.Show(
            "Сеанс завершён из-за бездействия. Требуется повторный вход.",
            "АС «Автомойка»",
            MessageBoxButton.OK,
            MessageBoxImage.Information);

        // Очищает текущую сессию и закрывает окно через SignOutRequested.
        _viewModel.EndSession();
    }
}
