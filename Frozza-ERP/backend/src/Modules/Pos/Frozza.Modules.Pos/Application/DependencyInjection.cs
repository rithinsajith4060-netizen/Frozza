using Microsoft.Extensions.DependencyInjection;

namespace Frozza.Modules.Pos.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddPosApplication(this IServiceCollection services)
    {
        services.AddScoped<IPosModuleService, PosModuleService>();
        return services;
    }
}

public interface IPosModuleService
{
    string ModuleName { get; }
    IReadOnlyList<string> Entities { get; }
}

public sealed class PosModuleService : IPosModuleService
{
    public string ModuleName => "Pos";
    public IReadOnlyList<string> Entities { get; } = new[] { "PosSale", "CashRegister" };
}
