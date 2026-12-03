using Automoyka.Core.Enums;

namespace Automoyka.Core.Interfaces;

/// <summary>
/// Проверка прав текущего пользователя на операции и видимость разделов (ТЗ 4.2.2).
/// </summary>
public interface IPermissionService
{
    /// <summary>Выполнен ли вход в систему.</summary>
    bool IsAuthenticated { get; }

    /// <summary>Наименование роли текущего пользователя (или null, если входа нет).</summary>
    string? CurrentRoleName { get; }

    /// <summary>Разрешено ли текущему пользователю указанное действие.</summary>
    bool Has(AppPermission permission);

    /// <summary>
    /// Проверка права с исключением при отказе — используется перед операциями записи.
    /// </summary>
    void Demand(AppPermission permission);
}
