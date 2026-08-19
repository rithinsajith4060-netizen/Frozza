using Frozza.Modules.Inventory.Application;
using Frozza.Modules.Inventory.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Frozza.Modules.Inventory;

public static class InventoryModule
{
    public static IServiceCollection AddInventoryModule(this IServiceCollection services)
    {
        services.AddInventoryApplication();
        services.AddInventoryInfrastructure();
        return services;
    }
}
