using Microsoft.Extensions.DependencyInjection;

namespace Frozza.Modules.Quality.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddQualityApplication(this IServiceCollection services)
    {
        services.AddScoped<IQualityModuleService, QualityModuleService>();
        return services;
    }
}

public interface IQualityModuleService
{
    string ModuleName { get; }
    IReadOnlyList<string> Entities { get; }
}

public sealed class QualityModuleService : IQualityModuleService
{
    public string ModuleName => "Quality";
    public IReadOnlyList<string> Entities { get; } = new[] { "Inspection", "NonConformance" };
}
