using System.Security.Claims;
using Frozza.BuildingBlocks.Exceptions;
using Frozza.Platform.Control.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Frozza.Platform.MultiTenancy;

public sealed class TenantMiddleware
{
    public const string TenantIdClaim = "tenantId";
    public const string CompanyIdClaim = "companyId";

    private readonly RequestDelegate _next;

    public TenantMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, TenantContext tenantContext, CurrentUser currentUser)
    {
        if (context.User.Identity?.IsAuthenticated == true)
        {
            var tenantClaim = context.User.FindFirstValue(TenantIdClaim)
                ?? context.User.FindFirstValue("extension_TenantId");

            if (string.IsNullOrWhiteSpace(tenantClaim) || !Guid.TryParse(tenantClaim, out var tenantId))
            {
                throw new TenantResolutionException("JWT is missing a valid tenantId claim.");
            }

            Guid? companyId = null;
            var companyClaim = context.User.FindFirstValue(CompanyIdClaim);
            if (Guid.TryParse(companyClaim, out var parsedCompany))
            {
                companyId = parsedCompany;
            }

            Guid? userId = null;
            var sub = context.User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? context.User.FindFirstValue("sub");
            if (Guid.TryParse(sub, out var parsedUser))
            {
                userId = parsedUser;
            }

            tenantContext.Set(tenantId, companyId, userId);

            var roles = context.User.FindAll(ClaimTypes.Role).Select(c => c.Value)
                .Concat(context.User.FindAll("roles").Select(c => c.Value))
                .Distinct()
                .ToArray();

            var permissions = context.User.FindAll("permission").Select(c => c.Value).Distinct().ToArray();
            var email = context.User.FindFirstValue(ClaimTypes.Email)
                ?? context.User.FindFirstValue("email");

            currentUser.Set(userId, email, roles, permissions);

            // Validate tenant exists in Control DB (connection resolved separately).
            var controlDb = context.RequestServices.GetRequiredService<ControlDbContext>();
            var exists = await controlDb.Tenants.AsNoTracking()
                .AnyAsync(t => t.TenantId == tenantId && t.Status == "Active");

            if (!exists)
            {
                throw new TenantResolutionException($"Tenant '{tenantId}' is not active or does not exist.");
            }
        }

        await _next(context);
    }
}
