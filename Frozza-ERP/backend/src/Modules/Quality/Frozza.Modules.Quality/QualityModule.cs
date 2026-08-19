using Frozza.Modules.Quality.Application;
using Frozza.Modules.Quality.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Frozza.Modules.Quality;

public static class QualityModule
{
    public static IServiceCollection AddQualityModule(this IServiceCollection services)
    {
        services.AddQualityApplication();
        services.AddQualityInfrastructure();
        return services;
    }
}
