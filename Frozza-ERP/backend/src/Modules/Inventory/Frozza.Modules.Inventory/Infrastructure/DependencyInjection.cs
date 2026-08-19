using Microsoft.Extensions.DependencyInjection;

namespace Frozza.Modules.Inventory.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInventoryInfrastructure(this IServiceCollection services)
    {
        return services;
    }
}
