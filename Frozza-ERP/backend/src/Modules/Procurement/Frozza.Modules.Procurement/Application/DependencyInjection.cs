using Microsoft.Extensions.DependencyInjection;

namespace Frozza.Modules.Procurement.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddProcurementApplication(this IServiceCollection services)
    {
        services.AddScoped<IProcurementModuleService, ProcurementModuleService>();
        return services;
    }
}

public interface IProcurementModuleService
{
    string ModuleName { get; }
    IReadOnlyList<string> Entities { get; }
}

public sealed class ProcurementModuleService : IProcurementModuleService
{
    public string ModuleName => "Procurement";
    public IReadOnlyList<string> Entities { get; } = new[] { "PurchaseRequisition", "PurchaseOrder", "Supplier" };
}
