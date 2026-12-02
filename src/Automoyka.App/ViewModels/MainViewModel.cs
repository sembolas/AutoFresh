using Automoyka.Core.Interfaces;
using Automoyka.Core.Models;

namespace Automoyka.App.ViewModels;

public class MainViewModel : ViewModelBase
{
    private readonly IAuthenticationService _authentication;

    public MainViewModel(IAuthenticationService authentication)
    {
        _authentication = authentication;
    }

    public string ApplicationTitle => "АС «Автомойка»";

    public User? CurrentUser => _authentication.CurrentUser;

    public string WelcomeMessage =>
        CurrentUser is null
            ? string.Empty
            : $"{CurrentUser.FullName} · роль: {CurrentUser.Role?.Name}";

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    private string _statusMessage = "Готово";
}
