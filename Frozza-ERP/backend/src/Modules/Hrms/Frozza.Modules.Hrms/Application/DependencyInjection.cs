using Microsoft.Extensions.DependencyInjection;

namespace Frozza.Modules.Hrms.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddHrmsApplication(this IServiceCollection services)
    {
        services.AddScoped<IHrmsModuleService, HrmsModuleService>();
        return services;
    }
}

public interface IHrmsModuleService
{
    string ModuleName { get; }
    IReadOnlyList<string> Entities { get; }
}

public sealed class HrmsModuleService : IHrmsModuleService
{
    public string ModuleName => "Hrms";
    public IReadOnlyList<string> Entities { get; } = new[] { "Employee", "LeaveRequest", "Attendance" };
}
