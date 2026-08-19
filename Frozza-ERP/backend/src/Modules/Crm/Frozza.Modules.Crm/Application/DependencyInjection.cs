using Microsoft.Extensions.DependencyInjection;

namespace Frozza.Modules.Crm.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddCrmApplication(this IServiceCollection services)
    {
        services.AddScoped<ICrmModuleService, CrmModuleService>();
        return services;
    }
}

public interface ICrmModuleService
{
    string ModuleName { get; }
    IReadOnlyList<string> Entities { get; }
}

public sealed class CrmModuleService : ICrmModuleService
{
    public string ModuleName => "Crm";
    public IReadOnlyList<string> Entities { get; } = new[] { "Lead", "Opportunity", "Contact" };
}
