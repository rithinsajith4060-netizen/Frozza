using Frozza.BuildingBlocks.Abstractions;
using Frozza.Platform.MultiTenancy;
using Microsoft.EntityFrameworkCore;

namespace Frozza.Platform.Persistence;

/// <summary>
/// Base tenant ERP DbContext. Modules can share one tenant database (hybrid model).
/// </summary>
public class TenantDbContext : DbContext
{
    private readonly ITenantContext _tenantContext;
    private readonly ITenantConnectionResolver _connectionResolver;

    public TenantDbContext(
        DbContextOptions<TenantDbContext> options,
        ITenantContext tenantContext,
        ITenantConnectionResolver connectionResolver) : base(options)
    {
        _tenantContext = tenantContext;
        _connectionResolver = connectionResolver;
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured && _tenantContext.IsResolved)
        {
            var cs = _connectionResolver.ResolveConnectionStringAsync(_tenantContext.TenantId)
                .GetAwaiter().GetResult();
            optionsBuilder.UseSqlServer(cs);
        }
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<TenantEntity>())
        {
            if (entry.State == EntityState.Added && _tenantContext.IsResolved)
            {
                entry.Entity.TenantId = _tenantContext.TenantId;
                entry.Entity.CompanyId ??= _tenantContext.CompanyId;
                entry.Entity.CreatedBy ??= _tenantContext.UserId;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.ModifiedAt = DateTimeOffset.UtcNow;
                entry.Entity.ModifiedBy = _tenantContext.UserId;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
