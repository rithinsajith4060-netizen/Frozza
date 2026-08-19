using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Frozza.Modules.Assets;
using Frozza.Modules.Crm;
using Frozza.Modules.Finance;
using Frozza.Modules.Hrms;
using Frozza.Modules.Inventory;
using Frozza.Modules.Manufacturing;
using Frozza.Modules.Pos;
using Frozza.Modules.Procurement;
using Frozza.Modules.Projects;
using Frozza.Modules.Quality;
using Frozza.Modules.Reporting;
using Frozza.Modules.Sales;
using Frozza.Modules.Service;
using Frozza.Platform;
using Frozza.Platform.Authentication;
using Frozza.Platform.Control.Entities;
using Frozza.Platform.Control.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((ctx, cfg) =>
    cfg.ReadFrom.Configuration(ctx.Configuration)
        .WriteTo.Console()
        .Enrich.FromLogContext());

builder.Services.AddFrozzaPlatform(builder.Configuration);

builder.Services
    .AddFinanceModule()
    .AddProcurementModule()
    .AddInventoryModule()
    .AddSalesModule()
    .AddCrmModule()
    .AddManufacturingModule()
    .AddHrmsModule()
    .AddProjectsModule()
    .AddServiceModule()
    .AddAssetsModule()
    .AddQualityModule()
    .AddPosModule()
    .AddReportingModule();

builder.Services.AddControllers()
    .AddApplicationPart(typeof(Frozza.Modules.Finance.Api.FinanceController).Assembly)
    .AddApplicationPart(typeof(Frozza.Modules.Procurement.Api.ProcurementController).Assembly)
    .AddApplicationPart(typeof(Frozza.Modules.Inventory.Api.InventoryController).Assembly)
    .AddApplicationPart(typeof(Frozza.Modules.Sales.Api.SalesController).Assembly)
    .AddApplicationPart(typeof(Frozza.Modules.Crm.Api.CrmController).Assembly)
    .AddApplicationPart(typeof(Frozza.Modules.Manufacturing.Api.ManufacturingController).Assembly)
    .AddApplicationPart(typeof(Frozza.Modules.Hrms.Api.HrmsController).Assembly)
    .AddApplicationPart(typeof(Frozza.Modules.Projects.Api.ProjectsController).Assembly)
    .AddApplicationPart(typeof(Frozza.Modules.Service.Api.ServiceController).Assembly)
    .AddApplicationPart(typeof(Frozza.Modules.Assets.Api.AssetsController).Assembly)
    .AddApplicationPart(typeof(Frozza.Modules.Quality.Api.QualityController).Assembly)
    .AddApplicationPart(typeof(Frozza.Modules.Pos.Api.PosController).Assembly)
    .AddApplicationPart(typeof(Frozza.Modules.Reporting.Api.ReportingController).Assembly);

builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddPolicy("frontend", policy =>
        policy.WithOrigins(
                builder.Configuration.GetSection("Cors:Origins").Get<string[]>()
                ?? ["http://localhost:5173"])
            .AllowAnyHeader()
            .AllowAnyMethod());
});

var app = builder.Build();

if (app.Configuration.GetValue("Platform:UseInMemory", false))
{
    await SeedInMemoryAsync(app.Services);
}
else if (app.Configuration.GetValue("Platform:MigrateOnStartup", true))
{
    await using var scope = app.Services.CreateAsyncScope();
    var control = scope.ServiceProvider.GetRequiredService<ControlDbContext>();
    await control.Database.EnsureCreatedAsync();
    await SeedControlDataAsync(control);
}

app.UseSerilogRequestLogging();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseCors("frontend");
app.UseFrozzaPlatform();
app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "healthy", product = "Frozza Matrix ERP" }));

app.Run();

static async Task SeedInMemoryAsync(IServiceProvider services)
{
    await using var scope = services.CreateAsyncScope();
    var control = scope.ServiceProvider.GetRequiredService<ControlDbContext>();
    await control.Database.EnsureCreatedAsync();
    await SeedControlDataAsync(control);
}

static async Task SeedControlDataAsync(ControlDbContext db)
{
    if (await db.Tenants.AnyAsync()) return;

    var aed = new Currency { Code = "AED", Name = "UAE Dirham", DecimalPlaces = 2 };
    var usd = new Currency { Code = "USD", Name = "US Dollar", DecimalPlaces = 2 };
    var ae = new Country { Code = "AE", Name = "United Arab Emirates" };
    var en = new Language { Code = "en", Name = "English" };
    var ar = new Language { Code = "ar", Name = "Arabic" };

    var tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    var companyId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    var userId = Guid.Parse("33333333-3333-3333-3333-333333333333");

    var tenant = new Tenant
    {
        TenantId = tenantId,
        TenantCode = "DEMO",
        TenantName = "Frozza Demo Tenant",
        IsolationMode = "Shared",
        Status = "Active",
        DatabaseMapping = new DatabaseMapping
        {
            TenantId = tenantId,
            IsolationMode = "Shared",
            DatabaseName = "Frozza_Shared",
            IsActive = true
        }
    };

    var company = new Company
    {
        CompanyId = companyId,
        TenantId = tenantId,
        CompanyCode = "HQ",
        CompanyName = "Frozza Demo HQ",
        CountryId = ae.CountryId,
        CurrencyId = aed.CurrencyId,
        Timezone = "Asia/Dubai"
    };

    var user = new PlatformUser
    {
        UserId = userId,
        TenantId = tenantId,
        Email = "admin@frozza.local",
        Name = "Demo Admin",
        IdentityProviderId = userId.ToString(),
        Status = "Active"
    };

    var role = new Role { TenantId = tenantId, RoleName = "FinanceManager" };
    var permissions = new[]
    {
        new Permission { Module = "Finance", Resource = "Invoice", Action = "Create" },
        new Permission { Module = "Finance", Resource = "Invoice", Action = "Approve" },
        new Permission { Module = "Finance", Resource = "Invoice", Action = "View" },
        new Permission { Module = "Inventory", Resource = "Stock", Action = "View" },
        new Permission { Module = "Inventory", Resource = "Stock", Action = "Adjust" },
        new Permission { Module = "HRMS", Resource = "Employee", Action = "Create" },
        new Permission { Module = "HRMS", Resource = "Employee", Action = "View" },
    };

    db.Currencies.AddRange(aed, usd);
    db.Countries.Add(ae);
    db.Languages.AddRange(en, ar);
    db.Tenants.Add(tenant);
    db.Companies.Add(company);
    db.Users.Add(user);
    db.Roles.Add(role);
    db.Permissions.AddRange(permissions);
    await db.SaveChangesAsync();

    db.UserRoles.Add(new UserRole { UserId = userId, RoleId = role.RoleId });
    foreach (var p in permissions)
    {
        db.RolePermissions.Add(new RolePermission { RoleId = role.RoleId, PermissionId = p.PermissionId });
    }

    await db.SaveChangesAsync();
}

public partial class Program;

namespace Frozza.Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class DevAuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public DevAuthController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        /// <summary>
        /// Issues a local JWT for development. Claims contain tenantId/companyId — never database names.
        /// </summary>
        [HttpPost("dev-token")]
        public ActionResult<object> IssueDevToken([FromBody] DevTokenRequest? request)
        {
            var jwt = _configuration.GetSection("Jwt").Get<JwtOptions>() ?? new JwtOptions();
            if (!jwt.UseDevTokens || string.IsNullOrWhiteSpace(jwt.DevSigningKey))
            {
                return BadRequest(new { error = "Dev tokens are disabled." });
            }

            var tenantId = request?.TenantId ?? Guid.Parse("11111111-1111-1111-1111-111111111111");
            var companyId = request?.CompanyId ?? Guid.Parse("22222222-2222-2222-2222-222222222222");
            var userId = request?.UserId ?? Guid.Parse("33333333-3333-3333-3333-333333333333");

            var claims = new List<Claim>
            {
                new("sub", userId.ToString()),
                new("tenantId", tenantId.ToString()),
                new("companyId", companyId.ToString()),
                new("email", request?.Email ?? "admin@frozza.local"),
                new("roles", "FinanceManager"),
                new("permission", "Finance.Invoice.Create"),
                new("permission", "Finance.Invoice.Approve"),
                new("permission", "Finance.Invoice.View")
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.DevSigningKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.AddHours(8),
                signingCredentials: credentials);

            return Ok(new
            {
                access_token = new JwtSecurityTokenHandler().WriteToken(token),
                token_type = "Bearer",
                expires_in = 28800,
                tenantId,
                companyId,
                userId
            });
        }
    }

    public record DevTokenRequest(Guid? TenantId, Guid? CompanyId, Guid? UserId, string? Email);
}
