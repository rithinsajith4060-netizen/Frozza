using Microsoft.Extensions.DependencyInjection;

namespace Frozza.Modules.Inventory.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddInventoryApplication(this IServiceCollection services)
    {
        services.AddScoped<IInventoryModuleService, InventoryModuleService>();
        return services;
    }
}

public interface IInventoryModuleService
{
    string ModuleName { get; }
    IReadOnlyList<string> Entities { get; }
}

public sealed class InventoryModuleService : IInventoryModuleService
{
    public string ModuleName => "Inventory";
    public IReadOnlyList<string> Entities { get; } = new[] { "Product", "Warehouse", "StockBalance", "StockMovement" };
}
