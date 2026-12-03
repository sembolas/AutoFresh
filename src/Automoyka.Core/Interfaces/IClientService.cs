using Automoyka.Core.Models;

namespace Automoyka.Core.Interfaces;

/// <summary>Работа с клиентами, их автомобилями и автомобилями.</summary>
public interface IClientService
{
    /// <summary>Поиск клиентов по телефону или фамилии.</summary>
    Task<IReadOnlyList<Client>> SearchAsync(string? query, CancellationToken cancellationToken = default);

    /// <summary>Получить клиента по ID вместе с автомобилями и историей записей.</summary>
    Task<Client?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Создать клиента. Проверяет дубль по телефону.</summary>
    Task<Client> CreateAsync(Client client, CancellationToken cancellationToken = default);

    /// <summary>Обновить клиента. Проверяет дубль по телефону.</summary>
    Task UpdateAsync(Client client, CancellationToken cancellationToken = default);

    /// <summary>Проверка дубля по телефону.</summary>
    Task<bool> HasDuplicatePhoneAsync(string phone, int? excludeId, CancellationToken cancellationToken = default);
}
