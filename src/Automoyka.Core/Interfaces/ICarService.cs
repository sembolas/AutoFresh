using Automoyka.Core.Models;

namespace Automoyka.Core.Interfaces;

/// <summary>Работа с автомобилями, марками и моделями.</summary>
public interface ICarService
{
    /// <summary>Получить автомобили клиента.</summary>
    Task<IReadOnlyList<Car>> GetByClientIdAsync(int clientId, CancellationToken cancellationToken = default);

    /// <summary>Создать автомобиль. Проверяет дубль по госномеру.</summary>
    Task<Car> CreateAsync(Car car, CancellationToken cancellationToken = default);

    /// <summary>Обновить автомобиль. Проверяет дубль по госномеру.</summary>
    Task UpdateAsync(Car car, CancellationToken cancellationToken = default);

    /// <summary>Проверка дубля по госномеру.</summary>
    Task<bool> HasDuplicatePlateAsync(string plate, int? excludeId, CancellationToken cancellationToken = default);

    /// <summary>Все марки.</summary>
    Task<IReadOnlyList<Brand>> GetAllBrandsAsync(CancellationToken cancellationToken = default);

    /// <summary>Модели для указанной марки.</summary>
    Task<IReadOnlyList<Model>> GetModelsByBrandAsync(int brandId, CancellationToken cancellationToken = default);

    /// <summary>Все модели (с марками).</summary>
    Task<IReadOnlyList<Model>> GetAllModelsAsync(CancellationToken cancellationToken = default);

    /// <summary>Поиск автомобилей по госномеру или фамилии владельца.</summary>
    Task<IReadOnlyList<Car>> SearchAsync(string? query, CancellationToken cancellationToken = default);

    /// <summary>Удалить автомобиль (если с ним нет записей).</summary>
    Task DeleteAsync(int carId, CancellationToken cancellationToken = default);
}
