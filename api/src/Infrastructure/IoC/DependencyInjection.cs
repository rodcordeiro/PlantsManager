using Infrastructure.IoC.Common;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.IoC;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.RegisterDatabases(configuration);
        services.RegisterServices();
        services.RegisterRepositories();

        return services;
    }
}
