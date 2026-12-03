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

        context.Cars.Update(car);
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
}
