using Frozza.Modules.Manufacturing.Application;
using Frozza.Modules.Manufacturing.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Frozza.Modules.Manufacturing;

public static class ManufacturingModule
{
    public static IServiceCollection AddManufacturingModule(this IServiceCollection services)
    {
        services.AddManufacturingApplication();
        services.AddManufacturingInfrastructure();
        return services;
    }
}
