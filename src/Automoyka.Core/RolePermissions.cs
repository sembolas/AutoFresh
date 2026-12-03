using Automoyka.Core.Enums;

namespace Automoyka.Core;

/// <summary>
/// Матрица прав доступа «роль — операция» (ТЗ 4.2.2, раздел 3 ТЗ).
/// Права задаются по наименованию роли, так как в БД роль описывается только именем.
/// </summary>
public static class RolePermissions
{
    /// <summary>Все права — передаются администратору системы.</summary>
    private static readonly AppPermission[] All =
        (AppPermission[])Enum.GetValues(typeof(AppPermission));

    private static readonly IReadOnlyDictionary<string, IReadOnlySet<AppPermission>> Matrix =
        new Dictionary<string, IReadOnlySet<AppPermission>>(StringComparer.OrdinalIgnoreCase)
        {
            // Администратор: учётные записи, роли, настройка системы, все отчёты, журналы.
            [RoleNames.Administrator] = new HashSet<AppPermission>(All),

            // Оператор: клиенты, автомобили, расписание, создание/перенос/отмена записей.
            [RoleNames.Operator] = new HashSet<AppPermission>
            {
                AppPermission.ViewClients,
                AppPermission.ManageClients,
                AppPermission.ViewCars,
                AppPermission.ManageCars,
                AppPermission.ViewServices,
                AppPermission.ViewPosts,
                AppPermission.ViewSchedule,
                AppPermission.ManageBookings
            },

            // Руководитель: просмотр отчётов и статистики в пределах прав.
            [RoleNames.Manager] = new HashSet<AppPermission>
            {
                AppPermission.ViewClients,
                AppPermission.ViewCars,
                AppPermission.ViewServices,
                AppPermission.ViewPosts,
                AppPermission.ViewSchedule,
                AppPermission.ViewReports,
                AppPermission.ExportReports
            }
        };

    /// <summary>Известна ли роль в матрице прав.</summary>
    public static bool IsKnownRole(string? roleName) =>
        !string.IsNullOrWhiteSpace(roleName) && Matrix.ContainsKey(roleName);

    /// <summary>
    /// Права роли. Для неизвестной или пустой роли возвращается пустое множество —
    /// отсутствие прав безопаснее молчаливой выдачи доступа.
    /// </summary>
    public static IReadOnlySet<AppPermission> GetPermissions(string? roleName) =>
        roleName is not null && Matrix.TryGetValue(roleName, out var permissions)
            ? permissions
            : Empty;

    /// <summary>Есть ли у роли указанное право.</summary>
    public static bool HasPermission(string? roleName, AppPermission permission) =>
        GetPermissions(roleName).Contains(permission);

    private static readonly IReadOnlySet<AppPermission> Empty =
        new HashSet<AppPermission>();
}
