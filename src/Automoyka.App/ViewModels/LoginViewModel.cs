using System.Windows.Input;
using Automoyka.App.Infrastructure;
using Automoyka.Core.Interfaces;

namespace Automoyka.App.ViewModels;

/// <summary>Логика окна входа (ТЗ 4.2.1).</summary>
public class LoginViewModel : ViewModelBase
{
    private readonly IAuthenticationService _authentication;

    private string _login = string.Empty;
    private string _password = string.Empty;
    private string _errorMessage = string.Empty;
    private bool _isBusy;

    public LoginViewModel(IAuthenticationService authentication)
    {
        _authentication = authentication;
        SignInCommand = new RelayCommand(_ => SignIn(), _ => CanSignIn);
    }

    public string Login
    {
        get => _login;
        set
        {
            if (SetProperty(ref _login, value))
                ErrorMessage = string.Empty;
        }
    }

    /// <summary>Пароль передаётся из View, так как PasswordBox не поддерживает привязку.</summary>
    public string Password
    {
        get => _password;
        set => SetProperty(ref _password, value);
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        private set
        {
            if (SetProperty(ref _errorMessage, value))
                OnPropertyChanged(nameof(HasError));
        }
    }

    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

    public bool IsBusy
    {
        get => _isBusy;
        private set
        {
            if (SetProperty(ref _isBusy, value))
                CommandManager.InvalidateRequerySuggested();
        }
    }

    public RelayCommand SignInCommand { get; }

    /// <summary>Результат входа: окно закрывается с DialogResult = true.</summary>
    public bool SignInSucceeded { get; private set; }

    private bool CanSignIn => !IsBusy
                              && !string.IsNullOrWhiteSpace(Login)
                              && !string.IsNullOrEmpty(Password);

    public void SignIn()
    {
        IsBusy = true;
        ErrorMessage = string.Empty;

        try
        {
            var user = _authentication.SignInAsync(Login.Trim(), Password)
                .GetAwaiter().GetResult();

            if (user is null)
            {
                // В журнал не попадают пароли (ТЗ 4.1.9).
                AppLog.Info($"Неудачная попытка входа: логин «{Login.Trim()}».");
                ErrorMessage = "Неверный логин или пароль.";
                return;
            }

            AppLog.Info($"Вход выполнен: {user.Login}.");
            SignInSucceeded = true;
            OnPropertyChanged(nameof(SignInSucceeded));
        }
        catch (Exception ex)
        {
            AppLog.Error("Ошибка при входе в систему", ex);

            // Недоступность БД не должна считаться успешным входом (ТЗ 4.2.1).
            ErrorMessage = "Сервер базы данных недоступен. " +
                           (ex.InnerException?.Message ?? ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }
}
