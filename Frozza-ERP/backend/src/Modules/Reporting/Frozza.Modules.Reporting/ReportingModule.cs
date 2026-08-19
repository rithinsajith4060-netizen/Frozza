using Frozza.Modules.Reporting.Application;
using Frozza.Modules.Reporting.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Frozza.Modules.Reporting;

public static class ReportingModule
{
    public static IServiceCollection AddReportingModule(this IServiceCollection services)
    {
        services.AddReportingApplication();
        services.AddReportingInfrastructure();
        return services;
    }
}
