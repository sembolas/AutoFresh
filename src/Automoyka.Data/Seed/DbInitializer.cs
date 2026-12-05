using Automoyka.Core;
using Automoyka.Core.Enums;
using Automoyka.Core.Models;
using Automoyka.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Automoyka.Data.Seed;

/// <summary>
/// Инициализация базы данных: применение миграций и заполнение справочников (ТЗ 4.2.3, 4.2.4).
/// Вызывается однократно при запуске приложения; повторный вызов безопасен —
/// данные добавляются только при пустых таблицах.
/// </summary>
public static class DbInitializer
{
    public const string AdminLogin = "admin";
    public const string AdminPassword = "admin123";

    public static void Initialize(AutomoykaDbContext context)
    {
        context.Database.Migrate();

        SeedRoles(context);
        SeedUsers(context);
        SeedPosts(context);
        SeedServices(context);
        SeedCancelReasons(context);
        SeedBrandsAndModels(context);
    }

    private static void SeedRoles(AutomoykaDbContext context)
    {
        var known = new[] { RoleNames.Administrator, RoleNames.Operator, RoleNames.Manager };

        var existing = context.Roles.Select(r => r.Name).ToList();
        var missing = known.Except(existing).ToList();

        if (missing.Count == 0)
            return;

        context.Roles.AddRange(missing.Select(name => new Role { Name = name }));
        context.SaveChanges();
    }

    private static void SeedUsers(AutomoykaDbContext context)
    {
        if (context.Users.Any(u => u.Login == AdminLogin))
            return;

        var adminRole = context.Roles.First(r => r.Name == RoleNames.Administrator);

        context.Users.Add(new User
        {
            Login = AdminLogin,
            PasswordHash = PasswordHasher.Hash(AdminPassword),
            FullName = "Системный администратор",
            RoleId = adminRole.Id,
            IsBlocked = false
        });

        context.SaveChanges();
    }

    private static void SeedPosts(AutomoykaDbContext context)
    {
        if (context.Posts.Any())
            return;

        context.Posts.AddRange(
            new Post { Name = "Бокс №1", Status = PostStatus.Active },
            new Post { Name = "Бокс №2", Status = PostStatus.Active },
            new Post { Name = "Бокс №3", Status = PostStatus.Active });

        context.SaveChanges();
    }

    private static void SeedServices(AutomoykaDbContext context)
    {
        if (context.Services.Any())
            return;

        context.Services.AddRange(
            new Service { Name = "Мойка кузова", Price = 500m, DurationMinutes = 20 },
            new Service { Name = "Комплексная мойка", Price = 1200m, DurationMinutes = 45 },
            new Service { Name = "Химчистка салона", Price = 1500m, DurationMinutes = 60 },
            new Service { Name = "Полировка", Price = 1200m, DurationMinutes = 40 });

        context.SaveChanges();
    }

    private static void SeedCancelReasons(AutomoykaDbContext context)
    {
        if (context.CancelReasons.Any())
            return;

        context.CancelReasons.AddRange(
            new CancelReason { Name = "Клиент не приехал" },
            new CancelReason { Name = "Перенос по просьбе клиента" },
            new CancelReason { Name = "Дубль записи" },
            new CancelReason { Name = "Пост в обслуживании" });

        context.SaveChanges();
    }

    /// <summary>
    /// Справочник марок и моделей: без него форму автомобиля нечем наполнить,
    /// поэтому базовой набор заводится вместе с остальными справочниками (ТЗ 4.4).
    /// </summary>
    private static void SeedBrandsAndModels(AutomoykaDbContext context)
    {
        if (context.Brands.Any())
            return;

        (string Brand, string[] Models)[] catalog =
        {
            ("Лада", new[] { "Веста", "Гранта", "Ларгус", "Нива Тревел" }),
            ("Тойота", new[] { "Камри", "Королла", "Раф-4" }),
            ("Киа", new[] { "Рио", "Сид", "Спортейдж" }),
            ("Хёндэ", new[] { "Солярис", "Крета", "Туссан" }),
            ("Фольксваген", new[] { "Поло", "Тигуан", "Гольф" }),
            ("Шкода", new[] { "Октавия", "Рапид", "Кодиак" }),
            ("Рено", new[] { "Логан", "Дастер", "Меган" }),
            ("Ниссан", new[] { "Кашкай", "Икстрейл", "Жук" }),
            ("БМВ", new[] { "3 серия", "X3", "X5" }),
            ("Мерседес-Бенц", new[] { "C-класс", "E-класс", "GLC" })
        };

        context.Brands.AddRange(catalog.Select(entry => new Brand
        {
            Name = entry.Brand,
            Models = entry.Models.Select(name => new Model { Name = name }).ToList()
        }));

        context.SaveChanges();
    }
}
