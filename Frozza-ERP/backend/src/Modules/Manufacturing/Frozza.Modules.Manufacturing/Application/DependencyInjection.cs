using Microsoft.Extensions.DependencyInjection;

namespace Frozza.Modules.Manufacturing.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddManufacturingApplication(this IServiceCollection services)
    {
        services.AddScoped<IManufacturingModuleService, ManufacturingModuleService>();
        return services;
    }
}

public interface IManufacturingModuleService
{
    string ModuleName { get; }
    IReadOnlyList<string> Entities { get; }
}

public sealed class ManufacturingModuleService : IManufacturingModuleService
{
    public string ModuleName => "Manufacturing";
    public IReadOnlyList<string> Entities { get; } = new[] { "BillOfMaterials", "WorkOrder", "ProductionOrder" };
}
