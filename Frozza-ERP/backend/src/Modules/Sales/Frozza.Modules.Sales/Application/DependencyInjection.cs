using Microsoft.Extensions.DependencyInjection;

namespace Frozza.Modules.Sales.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddSalesApplication(this IServiceCollection services)
    {
        services.AddScoped<ISalesModuleService, SalesModuleService>();
        return services;
    }
}

public interface ISalesModuleService
{
    string ModuleName { get; }
    IReadOnlyList<string> Entities { get; }
}

public sealed class SalesModuleService : ISalesModuleService
{
    public string ModuleName => "Sales";
    public IReadOnlyList<string> Entities { get; } = new[] { "SalesOrder", "Quotation", "Customer" };
}
