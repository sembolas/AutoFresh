using Automoyka.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Automoyka.Tests.Data;

public class ModelTests
{
    private static AutomoykaDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AutomoykaDbContext>()
            .UseNpgsql("Host=localhost;Database=automoyka_test;Username=postgres;Password=postgres")
            .Options;

        return new AutomoykaDbContext(options);
    }

    [Fact]
    public void Model_contains_all_expected_tables()
    {
        using var context = CreateContext();

        var tables = context.Model.GetEntityTypes()
            .Select(entity => entity.GetTableName())
            .ToList();

        Assert.Contains("Roles", tables);
        Assert.Contains("Users", tables);
        Assert.Contains("Clients", tables);
        Assert.Contains("Brands", tables);
        Assert.Contains("Models", tables);
        Assert.Contains("Cars", tables);
        Assert.Contains("Services", tables);
        Assert.Contains("Posts", tables);
        Assert.Contains("CancelReasons", tables);
        Assert.Contains("Bookings", tables);
    }

    [Fact]
    public void Booking_has_all_foreign_keys()
    {
        using var context = CreateContext();

        var booking = context.Model.FindEntityType(typeof(Automoyka.Core.Models.Booking));
        Assert.NotNull(booking);

        var foreignKeys = booking!.GetForeignKeys()
            .Select(fk => fk.Properties.Single().Name)
            .ToList();

        Assert.Contains("ClientId", foreignKeys);
        Assert.Contains("CarId", foreignKeys);
        Assert.Contains("ServiceId", foreignKeys);
        Assert.Contains("PostId", foreignKeys);
        Assert.Contains("CreatedById", foreignKeys);
        Assert.Contains("CancelledById", foreignKeys);
        Assert.Contains("CancelReasonId", foreignKeys);
    }
}
