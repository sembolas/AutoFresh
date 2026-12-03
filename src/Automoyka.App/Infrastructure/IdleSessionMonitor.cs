using System.Windows.Threading;

namespace Automoyka.App.Infrastructure;

/// <summary>
/// Контроль простоя пользователя (ТЗ 4.2.1: завершение сеанса по бездействию).
/// Активность отмечается из View (мышь/клавиатура); при превышении таймаута
/// возникает событие <see cref="IdleElapsed"/>.
/// </summary>
public sealed class IdleSessionMonitor : IDisposable
{
    private static readonly TimeSpan CheckInterval = TimeSpan.FromSeconds(30);

    private readonly DispatcherTimer _timer;
    private DateTime _lastActivity = DateTime.Now;

    public IdleSessionMonitor(TimeSpan timeout)
    {
        Timeout = timeout;

        _timer = new DispatcherTimer { Interval = CheckInterval };
        _timer.Tick += (_, _) =>
        {
            if (DateTime.Now - _lastActivity >= Timeout)
                IdleElapsed?.Invoke();
        };
    }

    public TimeSpan Timeout { get; }

    /// <summary>Простой превысил допустимое время.</summary>
    public event Action? IdleElapsed;

    public void NotifyActivity() => _lastActivity = DateTime.Now;

    public void Start()
    {
        _lastActivity = DateTime.Now;
        _timer.Start();
    }

    public void Stop() => _timer.Stop();

    public void Dispose() => _timer.Stop();
}
