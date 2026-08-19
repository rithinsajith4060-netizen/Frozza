using Frozza.Modules.Sales.Application;
using Frozza.Modules.Sales.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Frozza.Modules.Sales;

public static class SalesModule
{
    public static IServiceCollection AddSalesModule(this IServiceCollection services)
    {
        services.AddSalesApplication();
        services.AddSalesInfrastructure();
        return services;
    }
}
