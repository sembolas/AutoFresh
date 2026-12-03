namespace Automoyka.Core.Enums;

/// <summary>
/// Права на операции системы (ТЗ 4.2.2, раздел 3 «Роли пользователей»).
/// Каждое право соответствует операции или разделу интерфейса.
/// </summary>
public enum AppPermission
{
    /// <summary>Просмотр списка и карточек клиентов.</summary>
    ViewClients,

    /// <summary>Создание и редактирование клиентов.</summary>
    ManageClients,

    /// <summary>Просмотр автомобилей клиентов.</summary>
    ViewCars,

    /// <summary>Добавление и редактирование автомобилей.</summary>
    ManageCars,

    /// <summary>Просмотр справочника услуг.</summary>
    ViewServices,

    /// <summary>Ведение справочника услуг (цена, длительность, статус).</summary>
    ManageServices,

    /// <summary>Просмотр справочника постов (боксов).</summary>
    ViewPosts,

    /// <summary>Ведение постов и их статусов.</summary>
    ManagePosts,

    /// <summary>Просмотр расписания и свободных интервалов.</summary>
    ViewSchedule,

    /// <summary>Создание, перенос и отмена записей.</summary>
    ManageBookings,

    /// <summary>Просмотр отчётов и статистики.</summary>
    ViewReports,

    /// <summary>Экспорт отчётов (CSV).</summary>
    ExportReports,

    /// <summary>Управление учётными записями сотрудников и ролями.</summary>
    ManageUsers,

    /// <summary>Просмотр журнала событий и аудита.</summary>
    ViewAuditLog
}
