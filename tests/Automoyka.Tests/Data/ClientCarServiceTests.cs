using Automoyka.Core;
using Automoyka.Core.Enums;
using Automoyka.Core.Models;
using Automoyka.Data.Context;
using Automoyka.Data.Services;
using Microsoft.EntityFrameworkCore;

namespace Automoyka.Tests.Data;

/// <summary>
/// Проверка правил работы с клиентами и автомобилями (этап 5): запрет дублей
/// по телефону и госномеру, поиск по госномеру, ограничение на удаление
/// автомобиля, связанного с записями (ТЗ 4.3, ТЗ 5 «Ограничения целостности»).
/// Тесты идут через InMemory-провайдер — живая PostgreSQL не требуется.
/// </summary>
public class ClientCarServiceTests
{
    /// <summary>Фабрика контекстов на изолированной InMemory-базе (у теста своя база).</summary>
    private sealed class InMemoryContextFactory : IDbContextFactory<AutomoykaDbContext>
    {
        private readonly DbContextOptions<AutomoykaDbContext> _options =
            new DbContextOptionsBuilder<AutomoykaDbContext>()
                .UseInMemoryDatabase($"automoyka_test_{Guid.NewGuid()}")
                .Options;

        public AutomoykaDbContext CreateDbContext() => new(_options);

        public Task<AutomoykaDbContext> CreateDbContextAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(CreateDbContext());
    }

    private readonly InMemoryContextFactory _factory = new();
    private readonly ClientService _clients;
    private readonly CarService _cars;

    public ClientCarServiceTests()
    {
        _clients = new ClientService(_factory);
        _cars = new CarService(_factory);
    }

    /// <summary>Создаёт марку с моделью и возвращает модель для привязки автомобиля.</summary>
    private async Task<Model> AddModelAsync(string brandName = "Лада", string modelName = "Веста")
    {
        await using var context = _factory.CreateDbContext();

        var model = new Model { Name = modelName, Brand = new Brand { Name = brandName } };
        context.Models.Add(model);
        await context.SaveChangesAsync();

        return model;
    }

    private static Client NewClient(string phone, string lastName = "Иванов", string firstName = "Иван") =>
        new() { LastName = lastName, FirstName = firstName, Phone = phone };

    // --- Дубли телефонов ---

    [Fact]
    public async Task CreateClientAsync_RejectsDuplicatePhone()
    {
        await _clients.CreateAsync(NewClient("+79990000001"));

        var error = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _clients.CreateAsync(NewClient("+79990000001", "Петров", "Пётр")));

        Assert.Contains("+79990000001", error.Message);
    }

    [Fact]
    public async Task UpdateClientAsync_KeepsOwnPhoneWithoutDuplicateConflict()
    {
        var client = await _clients.CreateAsync(NewClient("+79990000002"));
        client.LastName = "Сидоров";

        await _clients.UpdateAsync(client);

        var stored = await _clients.GetByIdAsync(client.Id);
        Assert.Equal("Сидоров", stored!.LastName);
        Assert.Equal("+79990000002", stored.Phone);
    }

    [Fact]
    public async Task UpdateClientAsync_RejectsPhoneOfAnotherClient()
    {
        var first = await _clients.CreateAsync(NewClient("+79990000003"));
        var second = await _clients.CreateAsync(NewClient("+79990000004", "Петров", "Пётр"));

        second.Phone = first.Phone;

        await Assert.ThrowsAsync<InvalidOperationException>(() => _clients.UpdateAsync(second));
    }

    [Fact]
    public async Task CreateClientAsync_RejectsMalformedPhone()
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _clients.CreateAsync(NewClient("+7999")));
    }

    // --- Дубли госномеров ---

    [Fact]
    public async Task CreateCarAsync_RejectsDuplicatePlate()
    {
        var client = await _clients.CreateAsync(NewClient("+79990000005"));
        var model = await AddModelAsync();

        await _cars.CreateAsync(new Car
        {
            ClientId = client.Id,
            ModelId = model.Id,
            PlateNumber = "А123ВВ"
        });

        var error = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _cars.CreateAsync(new Car
            {
                ClientId = client.Id,
                ModelId = model.Id,
                PlateNumber = "А123ВВ"
            }));

        Assert.Contains("А123ВВ", error.Message);
    }

    [Fact]
    public async Task UpdateCarAsync_AllowsOwnPlateAndStoresChanges()
    {
        var client = await _clients.CreateAsync(NewClient("+79990000006"));
        var model = await AddModelAsync("Тойота", "Камри");

        var car = await _cars.CreateAsync(new Car
        {
            ClientId = client.Id,
            ModelId = model.Id,
            PlateNumber = "О777НН"
        });

        car.PlateNumber = "М111ТТ";
        await _cars.UpdateAsync(car);

        var stored = await _cars.GetByClientIdAsync(client.Id);
        Assert.Equal("М111ТТ", stored.Single().PlateNumber);
        Assert.Equal("Камри", stored.Single().Model!.Name);
    }

    [Fact]
    public async Task UpdateCarAsync_MovesCarToAnotherOwner()
    {
        var from = await _clients.CreateAsync(NewClient("+79990000012", "Громов", "Артём"));
        var to = await _clients.CreateAsync(NewClient("+79990000013", "Зайцева", "Мария"));
        var model = await AddModelAsync();

        var car = await _cars.CreateAsync(new Car
        {
            ClientId = from.Id,
            ModelId = model.Id,
            PlateNumber = "Т777ОО"
        });

        car.ClientId = to.Id;
        await _cars.UpdateAsync(car);

        Assert.Empty(await _cars.GetByClientIdAsync(from.Id));
        Assert.Single(await _cars.GetByClientIdAsync(to.Id));
    }

    [Fact]
    public async Task UpdateCarAsync_UnknownId_Throws()
    {
        var model = await AddModelAsync();

        await Assert.ThrowsAsync<InvalidOperationException>(() => _cars.UpdateAsync(new Car
        {
            Id = 9999,
            ClientId = 1,
            ModelId = model.Id,
            PlateNumber = "Х100ММ"
        }));
    }

    [Fact]
    public async Task CreateCarAsync_RejectsMalformedPlate()
    {
        var client = await _clients.CreateAsync(NewClient("+79990000007"));
        var model = await AddModelAsync();

        await Assert.ThrowsAsync<ArgumentException>(() => _cars.CreateAsync(new Car
        {
            ClientId = client.Id,
            ModelId = model.Id,
            PlateNumber = "12345"
        }));
    }

    // --- Поиск ---

    [Fact]
    public async Task SearchClientsAsync_FindsByLowerCasePlateAndLoadsModel()
    {
        var client = await _clients.CreateAsync(NewClient("+79990000008"));
        var model = await AddModelAsync("БМВ", "Икс5");

        await _cars.CreateAsync(new Car
        {
            ClientId = client.Id,
            ModelId = model.Id,
            PlateNumber = "У500РР"
        });

        var found = await _clients.SearchAsync("у500рр");

        var foundClient = Assert.Single(found);
        Assert.Equal(client.Id, foundClient.Id);

        // Марка и модель должны быть подгружены — на них опирается карточка клиента.
        var car = Assert.Single(foundClient.Cars);
        Assert.Equal("БМВ", car.Model?.Brand?.Name);
        Assert.Equal("Икс5", car.Model?.Name);
    }

    [Fact]
    public async Task SearchCarsAsync_FindsByOwnerLastName()
    {
        var client = await _clients.CreateAsync(NewClient("+79990000009", "Громов", "Артём"));
        var model = await AddModelAsync();

        await _cars.CreateAsync(new Car
        {
            ClientId = client.Id,
            ModelId = model.Id,
            PlateNumber = "С200ТТ"
        });

        var found = await _cars.SearchAsync("громов");

        var car = Assert.Single(found);
        Assert.Equal("С200ТТ", car.PlateNumber);
        Assert.Equal("Громов", car.Client!.LastName);
    }

    // --- Удаление ---

    [Fact]
    public async Task DeleteCarAsync_RemovesCarWithoutBookings()
    {
        var client = await _clients.CreateAsync(NewClient("+79990000010"));
        var model = await AddModelAsync();

        var car = await _cars.CreateAsync(new Car
        {
            ClientId = client.Id,
            ModelId = model.Id,
            PlateNumber = "У333НН"
        });

        await _cars.DeleteAsync(car.Id);

        Assert.Empty(await _cars.GetByClientIdAsync(client.Id));
    }

    [Fact]
    public async Task DeleteCarAsync_BlocksCarReferencedByBooking()
    {
        var client = await _clients.CreateAsync(NewClient("+79990000011"));
        var model = await AddModelAsync();

        var car = await _cars.CreateAsync(new Car
        {
            ClientId = client.Id,
            ModelId = model.Id,
            PlateNumber = "Н444ОО"
        });

        await AddBookingAsync(client, car);

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => _cars.DeleteAsync(car.Id));

        Assert.Contains("Н444ОО", error.Message);
        Assert.Single(await _cars.GetByClientIdAsync(client.Id));
    }

    [Fact]
    public async Task DeleteCarAsync_UnknownId_Throws()
    {
        await Assert.ThrowsAsync<InvalidOperationException>(() => _cars.DeleteAsync(9999));
    }

    /// <summary>Запись, ссылающаяся на автомобиль (нужны услуга, пост и создатель).</summary>
    private async Task AddBookingAsync(Client client, Car car)
    {
        await using var context = _factory.CreateDbContext();

        var booking = new Booking
        {
            ClientId = client.Id,
            CarId = car.Id,
            Service = new Service { Name = "Мойка кузова", Price = 500m, DurationMinutes = 20 },
            Post = new Post { Name = "Бокс №1", Status = PostStatus.Active },
            CreatedBy = new User
            {
                Login = "operator",
                FullName = "Оператор тест",
                PasswordHash = "hash",
                Role = new Role { Name = RoleNames.Operator }
            },
            StartTime = new DateTime(2026, 12, 10, 9, 0, 0, DateTimeKind.Utc),
            EndTime = new DateTime(2026, 12, 10, 9, 20, 0, DateTimeKind.Utc),
            Status = BookingStatus.Planned,
            Price = 500m,
            CreatedAt = new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc)
        };

        context.Bookings.Add(booking);
        await context.SaveChangesAsync();
    }
}
