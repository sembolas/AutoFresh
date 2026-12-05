using Automoyka.App.Services;
using Automoyka.Core.Interfaces;
using Automoyka.Data.Context;
using Automoyka.Data.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Automoyka.App.Infrastructure;

/// <summary>
/// Сборка контейнера зависимостей приложения (ТЗ 4.1.13: единые подходы к архитектуре).
/// </summary>
public static class AppServices
{
    public static IConfiguration BuildConfiguration() =>
        new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile("appsettings.Local.json", optional: true)
            .Build();

    public static ServiceProvider BuildServiceProvider(IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Automoyka")
            ?? throw new InvalidOperationException(
                "Строка подключения ConnectionStrings:Automoyka не найдена в appsettings.json.");

        var services = new ServiceCollection();

        services.AddSingleton(configuration);

        services.AddDbContextFactory<AutomoykaDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddSingleton<IAuthenticationService, AuthenticationService>();
        services.AddSingleton<IPermissionService, PermissionService>();
        services.AddSingleton<IClientService, ClientService>();
        services.AddSingleton<ICarService, CarService>();

        services.AddTransient<ViewModels.LoginViewModel>();
        services.AddTransient<ViewModels.MainViewModel>();
        services.AddTransient<ViewModels.ClientsViewModel>();
        services.AddTransient<ViewModels.CarsViewModel>();
        services.AddSingleton<System.Func<ViewModels.ClientsViewModel>>(
            sp => () => sp.GetRequiredService<ViewModels.ClientsViewModel>());
        services.AddSingleton<System.Func<ViewModels.CarsViewModel>>(
            sp => () => sp.GetRequiredService<ViewModels.CarsViewModel>());

        return services.BuildServiceProvider();
    }
}
