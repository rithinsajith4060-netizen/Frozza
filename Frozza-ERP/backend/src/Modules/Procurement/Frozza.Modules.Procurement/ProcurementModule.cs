using Frozza.Modules.Procurement.Application;
using Frozza.Modules.Procurement.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Frozza.Modules.Procurement;

public static class ProcurementModule
{
    public static IServiceCollection AddProcurementModule(this IServiceCollection services)
    {
        services.AddProcurementApplication();
        services.AddProcurementInfrastructure();
        return services;
    }
}
