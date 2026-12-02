using Automoyka.Core.Models;

namespace Automoyka.Core.Interfaces;

/// <summary>Вход в систему и хранение текущего пользователя.</summary>
public interface IAuthenticationService
{
    User? CurrentUser { get; }
    bool IsAuthenticated { get; }

    Task<User?> SignInAsync(string login, string password, CancellationToken cancellationToken = default);
    void SignOut();
}
