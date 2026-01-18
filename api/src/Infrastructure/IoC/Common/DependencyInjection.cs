using Application.Interfaces;
using Application.Services;
using Application.Workers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.IoC.Common;

public static class DependencyInjection
{
    public static IServiceCollection RegisterDatabases(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default");
        if (String.IsNullOrWhiteSpace(connectionString)) throw new Exception("Connection string não definida");

        services.AddDbContext<PlantManagerDbContext>(options =>
             options.UseMySql(
                configuration.GetConnectionString("Default"),
                ServerVersion.AutoDetect(
                    connectionString
                )
             )
        );

        return services;
    }
    public static IServiceCollection RegisterServices(this IServiceCollection services)
    {

        services.AddScoped<ITelemetryService, TelemetryService>();

        return services;
    }
    public static IServiceCollection RegisterHostedServices(this IServiceCollection services)
    {

        services.AddHostedService<TelemetryWorker>();

        return services;
    }
}
