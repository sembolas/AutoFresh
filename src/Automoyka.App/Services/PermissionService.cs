using System.Security;
using Automoyka.Core;
using Automoyka.Core.Enums;
using Automoyka.Core.Interfaces;
using Automoyka.App.Infrastructure;

namespace Automoyka.App.Services;

/// <summary>
/// Проверка прав текущего пользователя на операции и видимость разделов (ТЗ 4.2.2).
/// Использует текущую сессию IAuthenticationService.
/// </summary>
public class PermissionService : IPermissionService
{
    private readonly IAuthenticationService _authentication;

    public PermissionService(IAuthenticationService authentication)
    {
        _authentication = authentication;
    }

    public bool IsAuthenticated => _authentication.IsAuthenticated;

    public string? CurrentRoleName => _authentication.CurrentUser?.Role?.Name;

    public bool Has(AppPermission permission)
    {
        if (CurrentRoleName is null)
            return false;

        return RolePermissions.HasPermission(CurrentRoleName, permission);
    }

    /// <summary>
    /// Требует право на выполнение операции. Выбрасывает <see cref="SecurityException"/>,
    /// если право отсутствует.
    /// </summary>
    public void Demand(AppPermission permission)
    {
        if (!Has(permission))
        {
            var msg = $"Доступ запрещён: требуется право «{permission}».";
            AppLog.Error(msg);
            throw new SecurityException(msg);
        }
    }
}
