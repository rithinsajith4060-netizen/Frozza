using Frozza.Modules.Projects.Application;
using Frozza.Modules.Projects.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Frozza.Modules.Projects;

public static class ProjectsModule
{
    public static IServiceCollection AddProjectsModule(this IServiceCollection services)
    {
        services.AddProjectsApplication();
        services.AddProjectsInfrastructure();
        return services;
    }
}
