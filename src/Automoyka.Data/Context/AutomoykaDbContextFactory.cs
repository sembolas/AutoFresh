using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Automoyka.Data.Context;

/// <summary>
/// Used by the "dotnet ef" tooling. The application itself builds the context
/// from appsettings.json in the App project.
/// </summary>
public class AutomoykaDbContextFactory : IDesignTimeDbContextFactory<AutomoykaDbContext>
{
    private const string DefaultConnectionString =
        "Host=localhost;Port=5432;Database=automoyka;Username=postgres;Password=postgres";

    public AutomoykaDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("AUTOMOYKA_DB")
                               ?? DefaultConnectionString;

        var options = new DbContextOptionsBuilder<AutomoykaDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new AutomoykaDbContext(options);
    }
}
