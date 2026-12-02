using Automoyka.Core;
using Automoyka.Core.Enums;
using Automoyka.Core.Models;
using Automoyka.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Automoyka.Data.Seed;

/// <summary>
/// Инициализация базы данных: применение миграций и заполнение справочников (ТЗ 4.2.3, 4.2.4).
/// Повторный вызов безопасен — данные добавляются только при пустых таблицах.
/// </summary>
public static class DbInitializer
{
    public const string AdminLogin = "admin";
    public const string AdminPassword = "admin123";

    public static async Task InitializeAsync(
        AutomoykaDbContext context,
        CancellationToken cancellationToken = default)
    {
        await context.Database.MigrateAsync(cancellationToken);

        await SeedRolesAsync(context, cancellationToken);
        await SeedUsersAsync(context, cancellationToken);
        await SeedPostsAsync(context, cancellationToken);
        await SeedServicesAsync(context, cancellationToken);
        await SeedCancelReasonsAsync(context, cancellationToken);
    }

    private static async Task SeedRolesAsync(
        AutomoykaDbContext context, CancellationToken cancellationToken)
    {
        var known = new[] { RoleNames.Administrator, RoleNames.Operator, RoleNames.Manager };

        var existing = await context.Roles.Select(r => r.Name).ToListAsync(cancellationToken);
        var missing = known.Except(existing).ToList();

        if (missing.Count == 0)
            return;

        context.Roles.AddRange(missing.Select(name => new Role { Name = name }));
        await context.SaveChangesAsync(cancellationToken);
    }

    private static async Task SeedUsersAsync(
        AutomoykaDbContext context, CancellationToken cancellationToken)
    {
        if (await context.Users.AnyAsync(u => u.Login == AdminLogin, cancellationToken))
            return;

        var adminRole = await context.Roles
            .FirstAsync(r => r.Name == RoleNames.Administrator, cancellationToken);

        context.Users.Add(new User
        {
            Login = AdminLogin,
            PasswordHash = PasswordHasher.Hash(AdminPassword),
            FullName = "Системный администратор",
            RoleId = adminRole.Id,
            IsBlocked = false
        });

        await context.SaveChangesAsync(cancellationToken);
    }

    private static async Task SeedPostsAsync(
        AutomoykaDbContext context, CancellationToken cancellationToken)
    {
        if (await context.Posts.AnyAsync(cancellationToken))
            return;

        context.Posts.AddRange(
            new Post { Name = "Бокс №1", Status = PostStatus.Active },
            new Post { Name = "Бокс №2", Status = PostStatus.Active },
            new Post { Name = "Бокс №3", Status = PostStatus.Active });

        await context.SaveChangesAsync(cancellationToken);
    }

    private static async Task SeedServicesAsync(
        AutomoykaDbContext context, CancellationToken cancellationToken)
    {
        if (await context.Services.AnyAsync(cancellationToken))
            return;

        context.Services.AddRange(
            new Service { Name = "Мойка кузова", Price = 500m, DurationMinutes = 20 },
            new Service { Name = "Комплексная мойка", Price = 1200m, DurationMinutes = 45 },
            new Service { Name = "Химчистка салона", Price = 1500m, DurationMinutes = 60 },
            new Service { Name = "Полировка", Price = 1200m, DurationMinutes = 40 });

        await context.SaveChangesAsync(cancellationToken);
    }

    private static async Task SeedCancelReasonsAsync(
        AutomoykaDbContext context, CancellationToken cancellationToken)
    {
        if (await context.CancelReasons.AnyAsync(cancellationToken))
            return;

        context.CancelReasons.AddRange(
            new CancelReason { Name = "Клиент не приехал" },
            new CancelReason { Name = "Перенос по просьбе клиента" },
            new CancelReason { Name = "Дубль записи" },
            new CancelReason { Name = "Пост в обслуживании" });

        await context.SaveChangesAsync(cancellationToken);
    }
}

/// <summary>Наименования ролей, используемые при инициализации и проверке прав.</summary>
public static class RoleNames
{
    public const string Administrator = "Администратор";
    public const string Operator = "Оператор";
    public const string Manager = "Руководитель";
}
