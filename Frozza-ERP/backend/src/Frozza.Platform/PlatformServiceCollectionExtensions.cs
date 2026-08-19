using Frozza.BuildingBlocks.Abstractions;
using Frozza.Platform.Audit;
using Frozza.Platform.Authentication;
using Frozza.Platform.Control.Persistence;
using Frozza.Platform.MultiTenancy;
using Frozza.Platform.Workflow;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Frozza.Platform;

public static class PlatformServiceCollectionExtensions
{
    public static IServiceCollection AddFrozzaPlatform(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<TenantContext>();
        services.AddScoped<ITenantContext>(sp => sp.GetRequiredService<TenantContext>());
        services.AddScoped<CurrentUser>();
        services.AddScoped<ICurrentUser>(sp => sp.GetRequiredService<CurrentUser>());
        services.AddScoped<ITenantConnectionResolver, TenantConnectionResolver>();
        services.AddScoped<IAuditService, AuditService>();
        services.AddScoped<IWorkflowEngine, WorkflowEngine>();

        var useInMemory = configuration.GetValue("Platform:UseInMemory", false);

        if (useInMemory)
        {
            services.AddDbContext<ControlDbContext>(options =>
                options.UseInMemoryDatabase("Frozza_Control"));
            services.AddDbContext<AuditDbContext>(options =>
                options.UseInMemoryDatabase("Frozza_Audit"));
        }
        else
        {
            services.AddDbContext<ControlDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("Control")));

            services.AddDbContext<AuditDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("Audit")
                    ?? configuration.GetConnectionString("Control")));
        }

        services.AddFrozzaAuthentication(configuration);

        return services;
    }

    public static IApplicationBuilder UseFrozzaPlatform(this IApplicationBuilder app)
    {
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseMiddleware<TenantMiddleware>();
        return app;
    }
}
