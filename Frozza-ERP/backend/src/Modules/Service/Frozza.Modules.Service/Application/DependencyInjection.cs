using Microsoft.Extensions.DependencyInjection;

namespace Frozza.Modules.Service.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddServiceApplication(this IServiceCollection services)
    {
        services.AddScoped<IServiceModuleService, ServiceModuleService>();
        return services;
    }
}

public interface IServiceModuleService
{
    string ModuleName { get; }
    IReadOnlyList<string> Entities { get; }
}

public sealed class ServiceModuleService : IServiceModuleService
{
    public string ModuleName => "Service";
    public IReadOnlyList<string> Entities { get; } = new[] { "ServiceRequest", "ServiceWorkOrder" };
}
