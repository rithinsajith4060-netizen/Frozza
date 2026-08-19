using Frozza.Modules.Crm.Application;
using Frozza.Modules.Crm.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Frozza.Modules.Crm;

public static class CrmModule
{
    public static IServiceCollection AddCrmModule(this IServiceCollection services)
    {
        services.AddCrmApplication();
        services.AddCrmInfrastructure();
        return services;
    }
}
