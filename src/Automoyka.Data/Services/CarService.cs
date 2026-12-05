using Automoyka.Core.Interfaces;
using Automoyka.Core.Models;
using Automoyka.Core.Validation;
using Automoyka.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Automoyka.Data.Services;

/// <summary>Доступ к данным автомобилей, марок и моделей.</summary>
public class CarService : ICarService
{
    private readonly IDbContextFactory<AutomoykaDbContext> _contextFactory;

    public CarService(IDbContextFactory<AutomoykaDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<IReadOnlyList<Car>> GetByClientIdAsync(int clientId, CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        return await context.Cars
            .Include(c => c.Model)
            .ThenInclude(m => m!.Brand)
            .Where(c => c.ClientId == clientId)
            .OrderByDescending(c => c.PlateNumber)
            .ToListAsync(cancellationToken);
    }

    public async Task<Car> CreateAsync(Car car, CancellationToken cancellationToken = default)
    {
        // Валидация.
        var plateError = Validators.ValidatePlateNumber(car.PlateNumber);
        if (plateError != null) throw new ArgumentException(plateError, nameof(car.PlateNumber));

        // Проверка дубля по госномеру.
        if (await HasDuplicatePlateAsync(car.PlateNumber, null, cancellationToken))
            throw new InvalidOperationException($"Автомобиль с госномером «{car.PlateNumber}» уже зарегистрирован.");

        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        context.Cars.Add(car);
        await context.SaveChangesAsync(cancellationToken);

        // Перечитываем с навигацией (модель + марка).
        return await context.Cars
            .Include(c => c.Model)
            .ThenInclude(m => m!.Brand)
            .AsNoTracking()
            .FirstAsync(c => c.Id == car.Id, cancellationToken);
    }

    public async Task UpdateAsync(Car car, CancellationToken cancellationToken = default)
    {
        // Валидация.
        var plateError = Validators.ValidatePlateNumber(car.PlateNumber);
        if (plateError != null) throw new ArgumentException(plateError, nameof(car.PlateNumber));

        // Проверка дубля (исключая себя).
        if (await HasDuplicatePlateAsync(car.PlateNumber, car.Id, cancellationToken))
            throw new InvalidOperationException($"Автомобиль с госномером «{car.PlateNumber}» уже зарегистрирован.");

        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var stored = await context.Cars.FirstOrDefaultAsync(c => c.Id == car.Id, cancellationToken)
            ?? throw new InvalidOperationException("Автомобиль не найден.");

        // Обновляются только поля автомобиля: связанные марка и модель не перезаписываются.
        stored.PlateNumber = car.PlateNumber;
        stored.ModelId = car.ModelId;
        stored.ClientId = car.ClientId;

        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> HasDuplicatePlateAsync(
        string plate,
        int? excludeId,
        CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var query = context.Cars.Where(c => c.PlateNumber == plate);
        if (excludeId.HasValue)
            query = query.Where(c => c.Id != excludeId.Value);

        return await query.AnyAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Brand>> GetAllBrandsAsync(CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        return await context.Brands
            .OrderBy(b => b.Name)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Model>> GetModelsByBrandAsync(int brandId, CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        return await context.Models
            .Include(m => m.Brand)
            .Where(m => m.BrandId == brandId)
            .OrderBy(m => m.Name)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Model>> GetAllModelsAsync(CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        return await context.Models
            .Include(m => m.Brand)
            .OrderBy(m => m.Brand!.Name)
            .ThenBy(m => m.Name)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Car>> SearchAsync(
        string? query,
        CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var cars = context.Cars
            .Include(c => c.Model)
            .ThenInclude(m => m!.Brand)
            .Include(c => c.Client)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query))
        {
            // Поиск без учёта регистра: госномера хранятся заглавными, а фамилию
            // оператор может ввести со строчной буквы.
            var text = query.Trim().ToLowerInvariant();

            cars = cars.Where(c =>
                c.PlateNumber.ToLower().Contains(text) ||
                c.Client!.LastName.ToLower().Contains(text) ||
                c.Client!.FirstName.ToLower().Contains(text));
        }

        return await cars
            .OrderBy(c => c.PlateNumber)
            .Take(200)
            .ToListAsync(cancellationToken);
    }

    public async Task DeleteAsync(int carId, CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var car = await context.Cars.FirstOrDefaultAsync(c => c.Id == carId, cancellationToken)
            ?? throw new InvalidOperationException("Автомобиль не найден.");

        // Госномер участвует в записях — удаление нарушило бы целостность (ТЗ 5: внешние ключи).
        var used = await context.Bookings.AnyAsync(b => b.CarId == carId, cancellationToken);
        if (used)
            throw new InvalidOperationException(
                $"Автомобиль «{car.PlateNumber}» участвует в записях, удаление запрещено.");

        context.Cars.Remove(car);
        await context.SaveChangesAsync(cancellationToken);
    }
}
