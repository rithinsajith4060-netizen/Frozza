using Frozza.BuildingBlocks.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Frozza.Platform.Audit;

public class AuditLog
{
    public Guid AuditId { get; set; } = Guid.NewGuid();
    public Guid TenantId { get; set; }
    public Guid? CompanyId { get; set; }
    public Guid? UserId { get; set; }
    public string Module { get; set; } = string.Empty;
    public string Entity { get; set; } = string.Empty;
    public string EntityId { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string? OldValue { get; set; }
    public string? NewValue { get; set; }
    public string? IpAddress { get; set; }
    public DateTimeOffset Timestamp { get; set; } = DateTimeOffset.UtcNow;
}

public interface IAuditService
{
    Task WriteAsync(AuditLog entry, CancellationToken cancellationToken = default);
}

public sealed class AuditService : IAuditService
{
    private readonly AuditDbContext _db;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;

    public AuditService(AuditDbContext db, ITenantContext tenantContext, ICurrentUser currentUser)
    {
        _db = db;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
    }

    public async Task WriteAsync(AuditLog entry, CancellationToken cancellationToken = default)
    {
        if (_tenantContext.IsResolved)
        {
            entry.TenantId = _tenantContext.TenantId;
            entry.CompanyId ??= _tenantContext.CompanyId;
            entry.UserId ??= _currentUser.UserId;
        }

        _db.AuditLogs.Add(entry);
        await _db.SaveChangesAsync(cancellationToken);
    }
}

public class AuditDbContext : DbContext
{
    public AuditDbContext(DbContextOptions<AuditDbContext> options) : base(options)
    {
    }

    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AuditLog>(e =>
        {
            e.ToTable("AuditLogs");
            e.HasKey(x => x.AuditId);
            e.HasIndex(x => new { x.TenantId, x.Timestamp });
            e.HasIndex(x => new { x.TenantId, x.Module, x.Entity, x.EntityId });
            e.Property(x => x.Module).HasMaxLength(100);
            e.Property(x => x.Entity).HasMaxLength(100);
            e.Property(x => x.EntityId).HasMaxLength(100);
            e.Property(x => x.Action).HasMaxLength(100);
            e.Property(x => x.IpAddress).HasMaxLength(64);
        });
    }
}
