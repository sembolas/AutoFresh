using System.Windows.Input;
using Automoyka.App.Infrastructure;
using Automoyka.Core.Enums;
using Automoyka.Core.Interfaces;
using Automoyka.Core.Models;

namespace Automoyka.App.ViewModels;

/// <summary>
/// Логика главного окна: навигация по разделам с учётом прав текущего
/// пользователя (ТЗ 4.2.2) и завершение сеанса.
/// </summary>
public class MainViewModel : ViewModelBase
{
    private readonly IAuthenticationService _authentication;
    private readonly IPermissionService _permissions;
    private readonly Func<ClientsViewModel> _clientsFactory;
    private readonly Func<CarsViewModel> _carsFactory;

    private ViewModelBase? _currentSection;
    private string _statusMessage = "Готово";

    public MainViewModel(IAuthenticationService authentication, IPermissionService permissions,
        Func<ClientsViewModel> clientsFactory, Func<CarsViewModel> carsFactory)
    {
        _authentication = authentication;
        _permissions = permissions;
        _clientsFactory = clientsFactory;
        _carsFactory = carsFactory;

        ClientsCommand = new RelayCommand(_ => OpenClients(), _ => CanViewClients);
        CarsCommand = new RelayCommand(_ => OpenCars(), _ => CanViewCars);
        ServicesCommand = new RelayCommand(_ => OpenSection("Услуги",
            "Справочник услуг, цены и длительность — этап 6."), _ => CanViewServices);
        PostsCommand = new RelayCommand(_ => OpenSection("Посты",
            "Справочник постов (боксов) и их статусы — этап 6."), _ => CanViewPosts);
        ScheduleCommand = new RelayCommand(_ => OpenSection("Расписание и записи",
            "Свободные интервалы, создание, перенос и отмена записей — этап 7."), _ => CanViewSchedule);
        ReportsCommand = new RelayCommand(_ => OpenSection("Отчёты",
            "Выручка, загрузка постов, отмены — этап 8."), _ => CanViewReports);
        UsersCommand = new RelayCommand(_ => OpenSection("Пользователи",
            "Учётные записи сотрудников и роли — этап 8."), _ => CanManageUsers);
        AuditCommand = new RelayCommand(_ => OpenSection("Журнал событий",
            "События системы и аудит значимых действий — этап 9."), _ => CanViewAudit);

        SignOutCommand = new RelayCommand(_ => EndSession());

        // Стартовый раздел зависит от прав: у оператора — расписание,
        // у руководителя — отчёты, у администратора — клиенты.
        OpenInitialSection();
    }

    public string ApplicationTitle => "АС «Автомойка»";

    public User? CurrentUser => _authentication.CurrentUser;

    public string WelcomeMessage =>
        CurrentUser is null
            ? string.Empty
            : $"{CurrentUser.FullName} · роль: {CurrentUser.Role?.Name}";

    /// <summary>Активный раздел рабочей области.</summary>
    public ViewModelBase? CurrentSection
    {
        get => _currentSection;
        private set => SetProperty(ref _currentSection, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    // --- Видимость разделов по правам (ТЗ 4.2.2) ---

    public bool CanViewClients => _permissions.Has(AppPermission.ViewClients);
    public bool CanViewCars => _permissions.Has(AppPermission.ViewCars);
    public bool CanViewServices => _permissions.Has(AppPermission.ViewServices);
    public bool CanViewPosts => _permissions.Has(AppPermission.ViewPosts);
    public bool CanViewSchedule => _permissions.Has(AppPermission.ViewSchedule);
    public bool CanViewReports => _permissions.Has(AppPermission.ViewReports);
    public bool CanManageUsers => _permissions.Has(AppPermission.ManageUsers);
    public bool CanViewAudit => _permissions.Has(AppPermission.ViewAuditLog);

    // --- Команды навигации ---

    public ICommand ClientsCommand { get; }
    public ICommand CarsCommand { get; }
    public ICommand ServicesCommand { get; }
    public ICommand PostsCommand { get; }
    public ICommand ScheduleCommand { get; }
    public ICommand ReportsCommand { get; }
    public ICommand UsersCommand { get; }
    public ICommand AuditCommand { get; }
    public ICommand SignOutCommand { get; }

    /// <summary>Запрос выхода из сеанса — окно закрывает главное окно.</summary>
    public event Action? SignOutRequested;

    private void OpenInitialSection()
    {
        if (CanViewClients)
            OpenClients();
        else if (CanViewSchedule)
            OpenSection("Расписание и записи", "Свободные интервалы, создание, перенос и отмена записей — этап 7.");
        else if (CanViewReports)
            OpenSection("Отчёты", "Выручка, загрузка постов, отмены — этап 8.");
        else if (CanManageUsers)
            OpenSection("Пользователи", "Учётные записи сотрудников и роли — этап 8.");
        else
            OpenSection("Главная", "Модули подключаются поэтапно согласно плану работ.");
    }

    private void OpenClients() => OpenSection(_clientsFactory(), "Клиенты");

    private void OpenCars() => OpenSection(_carsFactory(), "Автомобили");

    /// <summary>Открыть готовый экран раздела.</summary>
    private void OpenSection(ViewModelBase section, string title)
    {
        CurrentSection = section;
        StatusMessage = $"Раздел: {title}";
    }

    /// <summary>Открыть заглушку раздела, который ещё не реализован.</summary>
    private void OpenSection(string title, string description)
    {
        CurrentSection = new PlaceholderViewModel(title, description);
        StatusMessage = $"Раздел: {title}";
    }

    /// <summary>
    /// Завершение сеанса: очистка текущей сессии и закрытие главного окна.
    /// Повторный вход выполняется через окно авторизации (ТЗ 4.2.1).
    /// </summary>
    public void EndSession()
    {
        _authentication.SignOut();
        AppLog.Info("Сеанс завершён пользователем.");
        SignOutRequested?.Invoke();
    }
}
