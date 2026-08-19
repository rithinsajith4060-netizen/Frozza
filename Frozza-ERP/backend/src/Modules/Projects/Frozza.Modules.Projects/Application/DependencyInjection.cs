using Microsoft.Extensions.DependencyInjection;

namespace Frozza.Modules.Projects.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddProjectsApplication(this IServiceCollection services)
    {
        services.AddScoped<IProjectsModuleService, ProjectsModuleService>();
        return services;
    }
}

public interface IProjectsModuleService
{
    string ModuleName { get; }
    IReadOnlyList<string> Entities { get; }
}

public sealed class ProjectsModuleService : IProjectsModuleService
{
    public string ModuleName => "Projects";
    public IReadOnlyList<string> Entities { get; } = new[] { "Project", "ProjectTask", "Timesheet" };
}
