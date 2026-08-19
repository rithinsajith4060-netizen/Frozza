using Frozza.Platform.Control.Entities;
using Microsoft.EntityFrameworkCore;

namespace Frozza.Platform.Control.Persistence;

public class ControlDbContext : DbContext
{
    public ControlDbContext(DbContextOptions<ControlDbContext> options) : base(options)
    {
    }

    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<PlatformUser> Users => Set<PlatformUser>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<DatabaseMapping> DatabaseMappings => Set<DatabaseMapping>();
    public DbSet<Country> Countries => Set<Country>();
    public DbSet<Currency> Currencies => Set<Currency>();
    public DbSet<Language> Languages => Set<Language>();
    public DbSet<FeatureFlag> FeatureFlags => Set<FeatureFlag>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();
    public DbSet<SystemConfiguration> SystemConfigurations => Set<SystemConfiguration>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tenant>(e =>
        {
            e.ToTable("Tenants");
            e.HasKey(x => x.TenantId);
            e.HasIndex(x => x.TenantCode).IsUnique();
            e.Property(x => x.TenantCode).HasMaxLength(50).IsRequired();
            e.Property(x => x.TenantName).HasMaxLength(200).IsRequired();
            e.Property(x => x.Status).HasMaxLength(50);
            e.Property(x => x.IsolationMode).HasMaxLength(50);
        });

        modelBuilder.Entity<Company>(e =>
        {
            e.ToTable("Companies");
            e.HasKey(x => x.CompanyId);
            e.HasIndex(x => new { x.TenantId, x.CompanyCode }).IsUnique();
            e.HasOne(x => x.Tenant).WithMany(x => x.Companies).HasForeignKey(x => x.TenantId);
        });

        modelBuilder.Entity<PlatformUser>(e =>
        {
            e.ToTable("Users");
            e.HasKey(x => x.UserId);
            e.HasIndex(x => new { x.TenantId, x.Email }).IsUnique();
            e.HasOne(x => x.Tenant).WithMany(x => x.Users).HasForeignKey(x => x.TenantId);
        });

        modelBuilder.Entity<Role>(e =>
        {
            e.ToTable("Roles");
            e.HasKey(x => x.RoleId);
            e.HasIndex(x => new { x.TenantId, x.RoleName }).IsUnique();
            e.HasOne(x => x.Tenant).WithMany(x => x.Roles).HasForeignKey(x => x.TenantId);
        });

        modelBuilder.Entity<Permission>(e =>
        {
            e.ToTable("Permissions");
            e.HasKey(x => x.PermissionId);
            e.HasIndex(x => new { x.Module, x.Resource, x.Action }).IsUnique();
            e.Ignore(x => x.Code);
        });

        modelBuilder.Entity<RolePermission>(e =>
        {
            e.ToTable("RolePermissions");
            e.HasKey(x => new { x.RoleId, x.PermissionId });
            e.HasOne(x => x.Role).WithMany(x => x.RolePermissions).HasForeignKey(x => x.RoleId);
            e.HasOne(x => x.Permission).WithMany(x => x.RolePermissions).HasForeignKey(x => x.PermissionId);
        });

        modelBuilder.Entity<UserRole>(e =>
        {
            e.ToTable("UserRoles");
            e.HasKey(x => new { x.UserId, x.RoleId });
            e.HasOne(x => x.User).WithMany(x => x.UserRoles).HasForeignKey(x => x.UserId);
            e.HasOne(x => x.Role).WithMany(x => x.UserRoles).HasForeignKey(x => x.RoleId);
        });

        modelBuilder.Entity<DatabaseMapping>(e =>
        {
            e.ToTable("DatabaseMappings");
            e.HasKey(x => x.MappingId);
            e.HasIndex(x => x.TenantId).IsUnique();
            e.HasOne(x => x.Tenant).WithOne(x => x.DatabaseMapping).HasForeignKey<DatabaseMapping>(x => x.TenantId);
        });

        modelBuilder.Entity<Country>(e =>
        {
            e.ToTable("Countries");
            e.HasKey(x => x.CountryId);
            e.HasIndex(x => x.Code).IsUnique();
        });

        modelBuilder.Entity<Currency>(e =>
        {
            e.ToTable("Currencies");
            e.HasKey(x => x.CurrencyId);
            e.HasIndex(x => x.Code).IsUnique();
        });

        modelBuilder.Entity<Language>(e =>
        {
            e.ToTable("Languages");
            e.HasKey(x => x.LanguageId);
            e.HasIndex(x => x.Code).IsUnique();
        });

        modelBuilder.Entity<FeatureFlag>(e =>
        {
            e.ToTable("FeatureFlags");
            e.HasKey(x => x.FeatureFlagId);
            e.HasIndex(x => new { x.TenantId, x.Key }).IsUnique();
        });

        modelBuilder.Entity<Subscription>(e =>
        {
            e.ToTable("Subscriptions");
            e.HasKey(x => x.SubscriptionId);
        });

        modelBuilder.Entity<SystemConfiguration>(e =>
        {
            e.ToTable("SystemConfigurations");
            e.HasKey(x => x.ConfigurationId);
            e.HasIndex(x => new { x.TenantId, x.Key }).IsUnique();
        });
    }
}
