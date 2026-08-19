using Microsoft.Extensions.DependencyInjection;

namespace Frozza.Modules.Finance.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddFinanceApplication(this IServiceCollection services)
    {
        services.AddScoped<IFinanceModuleService, FinanceModuleService>();
        return services;
    }
}

public interface IFinanceModuleService
{
    string ModuleName { get; }
    IReadOnlyList<string> Entities { get; }
}

public sealed class FinanceModuleService : IFinanceModuleService
{
    public string ModuleName => "Finance";
    public IReadOnlyList<string> Entities { get; } = new[] { "Invoice", "JournalEntry", "Payment", "ChartOfAccount" };
}
