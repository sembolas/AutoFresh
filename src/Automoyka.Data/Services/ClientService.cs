using Automoyka.Core;
using Automoyka.Core.Interfaces;
using Automoyka.Core.Models;
using Automoyka.Core.Validation;
using Automoyka.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Automoyka.Data.Services;

/// <summary>Доступ к данным клиентов и их автомобилей (ТЗ 4.3: валидация).</summary>
public class ClientService : IClientService
{
    private readonly IDbContextFactory<AutomoykaDbContext> _contextFactory;

    public ClientService(IDbContextFactory<AutomoykaDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<IReadOnlyList<Client>> SearchAsync(
        string? query,
        CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        // Пустой запрос — весь список (не более 200 записей), ТЗ 4.3.1.
        var clients = context.Clients
            .Include(c => c.Cars)
            .ThenInclude(car => car.Model)
            .ThenInclude(model => model!.Brand)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query))
        {
            // Поиск без учёта регистра: госномера хранятся заглавными, а телефон
            // или фамилию могут ввести в другом регистре.
            var text = query.Trim().ToLowerInvariant();

            clients = clients.Where(c =>
                c.Phone.ToLower().Contains(text) ||
                c.LastName.ToLower().Contains(text) ||
                c.Cars.Any(car => car.PlateNumber.ToLower().Contains(text)));
        }

        return await clients
            .OrderBy(c => c.LastName)
            .ThenBy(c => c.FirstName)
            .Take(200)
            .ToListAsync(cancellationToken);
    }

    public async Task<Client?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        return await context.Clients
            .Include(c => c.Cars)
            .ThenInclude(car => car.Model)
            .ThenInclude(model => model!.Brand)
            .Include(c => c.Bookings)
            .ThenInclude(b => b.Car)
            .Include(c => c.Bookings)
            .ThenInclude(b => b.Service)
            .Include(c => c.Bookings)
            .ThenInclude(b => b.Post)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<Client> CreateAsync(Client client, CancellationToken cancellationToken = default)
    {
        // Валидация полей (ТЗ 4.3).
        var phoneError = Validators.ValidatePhone(client.Phone);
        if (phoneError != null) throw new ArgumentException(phoneError, nameof(client.Phone));

        var nameError = Validators.ValidateName(client.LastName);
        if (nameError != null) throw new ArgumentException(nameError, nameof(client.LastName));

        var nameError2 = Validators.ValidateName(client.FirstName);
        if (nameError2 != null) throw new ArgumentException(nameError2, nameof(client.FirstName));

        // Проверка дубля по телефону.
        if (await HasDuplicatePhoneAsync(client.Phone, null, cancellationToken))
            throw new InvalidOperationException($"Клиент с телефоном «{client.Phone}» уже зарегистрирован.");

        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        client.CreatedAt = DateTime.UtcNow;
        context.Clients.Add(client);
        await context.SaveChangesAsync(cancellationToken);

        // Перечитываем с навигационными свойствами.
        var created = await GetByIdAsync(client.Id, cancellationToken);
        return created ?? client;
    }

    public async Task UpdateAsync(Client client, CancellationToken cancellationToken = default)
    {
        // Валидация.
        var phoneError = Validators.ValidatePhone(client.Phone);
        if (phoneError != null) throw new ArgumentException(phoneError, nameof(client.Phone));

        var nameError = Validators.ValidateName(client.LastName);
        if (nameError != null) throw new ArgumentException(nameError, nameof(client.LastName));

        var nameError2 = Validators.ValidateName(client.FirstName);
        if (nameError2 != null) throw new ArgumentException(nameError2, nameof(client.FirstName));

        // Проверка дубля (исключая себя).
        if (await HasDuplicatePhoneAsync(client.Phone, client.Id, cancellationToken))
            throw new InvalidOperationException($"Клиент с телефоном «{client.Phone}» уже зарегистрирован.");

        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        context.Clients.Update(client);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> HasDuplicatePhoneAsync(
        string phone,
        int? excludeId,
        CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var query = context.Clients.Where(c => c.Phone == phone);
        if (excludeId.HasValue)
            query = query.Where(c => c.Id != excludeId.Value);

        return await query.AnyAsync(cancellationToken);
    }
}
