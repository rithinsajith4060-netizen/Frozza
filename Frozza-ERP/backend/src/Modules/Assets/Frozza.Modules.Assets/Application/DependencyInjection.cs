using Microsoft.Extensions.DependencyInjection;

namespace Frozza.Modules.Assets.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddAssetsApplication(this IServiceCollection services)
    {
        services.AddScoped<IAssetsModuleService, AssetsModuleService>();
        return services;
    }
}

public interface IAssetsModuleService
{
    string ModuleName { get; }
    IReadOnlyList<string> Entities { get; }
}

public sealed class AssetsModuleService : IAssetsModuleService
{
    public string ModuleName => "Assets";
    public IReadOnlyList<string> Entities { get; } = new[] { "Asset", "MaintenanceSchedule" };
}
