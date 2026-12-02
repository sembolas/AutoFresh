using Automoyka.Core.Models;

namespace Automoyka.Core.Interfaces;

/// <summary>Работа с клиентами и их автомобилями.</summary>
public interface IClientService
{
    Task<IReadOnlyList<Client>> SearchAsync(string? query, CancellationToken cancellationToken = default);
    Task<Client?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Client> CreateAsync(Client client, CancellationToken cancellationToken = default);
    Task UpdateAsync(Client client, CancellationToken cancellationToken = default);
}
