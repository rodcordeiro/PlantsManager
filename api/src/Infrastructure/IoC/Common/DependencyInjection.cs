using Application.Interfaces;
using Application.Services;
using Domain.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
// using Application.Workers;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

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

    public static IServiceCollection RegisterRepositories(this IServiceCollection services)
    {

        services.AddScoped<ITelemetryRepository, TelemetryRepository>();

        return services;
    }
    public static IServiceCollection RegisterServices(this IServiceCollection services)
    {

        services.AddScoped<ITelemetryService, TelemetryService>();
        return services;
    }
    public static IServiceCollection RegisterHostedServices(this IServiceCollection services)
    {

        // services.AddHostedService<TelemetryWorker>();

        return services;
    }


}
