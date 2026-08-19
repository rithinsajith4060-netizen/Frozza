using Frozza.Modules.Finance.Application;
using Frozza.Modules.Finance.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Frozza.Modules.Finance;

public static class FinanceModule
{
    public static IServiceCollection AddFinanceModule(this IServiceCollection services)
    {
        services.AddFinanceApplication();
        services.AddFinanceInfrastructure();
        return services;
    }
}
