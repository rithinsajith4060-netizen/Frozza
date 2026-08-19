using Microsoft.Extensions.DependencyInjection;

namespace Frozza.Modules.Reporting.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddReportingApplication(this IServiceCollection services)
    {
        services.AddScoped<IReportingModuleService, ReportingModuleService>();
        return services;
    }
}

public interface IReportingModuleService
{
    string ModuleName { get; }
    IReadOnlyList<string> Entities { get; }
}

public sealed class ReportingModuleService : IReportingModuleService
{
    public string ModuleName => "Reporting";
    public IReadOnlyList<string> Entities { get; } = new[] { "ReportDefinition" };
}
