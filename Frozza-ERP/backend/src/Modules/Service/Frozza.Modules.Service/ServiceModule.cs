using Frozza.Modules.Service.Application;
using Frozza.Modules.Service.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Frozza.Modules.Service;

public static class ServiceModule
{
    public static IServiceCollection AddServiceModule(this IServiceCollection services)
    {
        services.AddServiceApplication();
        services.AddServiceInfrastructure();
        return services;
    }
}
