using Frozza.Modules.Assets.Application;
using Frozza.Modules.Assets.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Frozza.Modules.Assets;

public static class AssetsModule
{
    public static IServiceCollection AddAssetsModule(this IServiceCollection services)
    {
        services.AddAssetsApplication();
        services.AddAssetsInfrastructure();
        return services;
    }
}
