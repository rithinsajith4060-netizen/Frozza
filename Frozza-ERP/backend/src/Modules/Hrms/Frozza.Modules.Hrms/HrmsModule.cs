using Frozza.Modules.Hrms.Application;
using Frozza.Modules.Hrms.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Frozza.Modules.Hrms;

public static class HrmsModule
{
    public static IServiceCollection AddHrmsModule(this IServiceCollection services)
    {
        services.AddHrmsApplication();
        services.AddHrmsInfrastructure();
        return services;
    }
}
