using Frozza.Modules.Pos.Application;
using Frozza.Modules.Pos.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Frozza.Modules.Pos;

public static class PosModule
{
    public static IServiceCollection AddPosModule(this IServiceCollection services)
    {
        services.AddPosApplication();
        services.AddPosInfrastructure();
        return services;
    }
}
