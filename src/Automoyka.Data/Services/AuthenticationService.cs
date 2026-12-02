using Automoyka.Core;
using Automoyka.Core.Interfaces;
using Automoyka.Core.Models;
using Automoyka.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Automoyka.Data.Services;

/// <summary>
/// Аутентификация пользователей (ТЗ 4.2.1). Проверяет логин и пароль,
/// блокирует вход для заблокированных учётных записей.
/// </summary>
public class AuthenticationService : IAuthenticationService
{
    private readonly IDbContextFactory<AutomoykaDbContext> _contextFactory;

    public AuthenticationService(IDbContextFactory<AutomoykaDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public User? CurrentUser { get; private set; }

    public bool IsAuthenticated => CurrentUser is not null;

    public async Task<User?> SignInAsync(
        string login,
        string password,
        CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var user = await context.Users
            .Include(u => u.Role)
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Login == login, cancellationToken);

        // Same message for a missing login and a wrong password (ТЗ 4.1.9).
        if (user is null || user.IsBlocked || !PasswordHasher.Verify(password, user.PasswordHash))
        {
            return null;
        }

        CurrentUser = user;
        return user;
    }

    public void SignOut() => CurrentUser = null;
}
