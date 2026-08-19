namespace Frozza.Platform.Control.Entities;

public class Tenant
{
    public Guid TenantId { get; set; } = Guid.NewGuid();
    public string TenantCode { get; set; } = string.Empty;
    public string TenantName { get; set; } = string.Empty;
    public string Status { get; set; } = "Active";
    public string IsolationMode { get; set; } = "Shared"; // Shared | Dedicated
    public string? DatabaseServer { get; set; }
    public string? DatabaseName { get; set; }
    public string? ConnectionSecretName { get; set; }
    public DateTimeOffset CreatedDate { get; set; } = DateTimeOffset.UtcNow;

    public ICollection<Company> Companies { get; set; } = new List<Company>();
    public ICollection<PlatformUser> Users { get; set; } = new List<PlatformUser>();
    public ICollection<Role> Roles { get; set; } = new List<Role>();
    public DatabaseMapping? DatabaseMapping { get; set; }
}

public class Company
{
    public Guid CompanyId { get; set; } = Guid.NewGuid();
    public Guid TenantId { get; set; }
    public string CompanyCode { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public Guid? CountryId { get; set; }
    public Guid? CurrencyId { get; set; }
    public string Timezone { get; set; } = "UTC";
    public string Status { get; set; } = "Active";

    public Tenant? Tenant { get; set; }
    public Country? Country { get; set; }
    public Currency? Currency { get; set; }
}

public class PlatformUser
{
    public Guid UserId { get; set; } = Guid.NewGuid();
    public Guid TenantId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? IdentityProviderId { get; set; }
    public string Status { get; set; } = "Active";

    public Tenant? Tenant { get; set; }
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}

public class Role
{
    public Guid RoleId { get; set; } = Guid.NewGuid();
    public Guid TenantId { get; set; }
    public string RoleName { get; set; } = string.Empty;

    public Tenant? Tenant { get; set; }
    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}

public class Permission
{
    public Guid PermissionId { get; set; } = Guid.NewGuid();
    public string Module { get; set; } = string.Empty;
    public string Resource { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;

    public string Code => $"{Module}.{Resource}.{Action}";

    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}

public class RolePermission
{
    public Guid RoleId { get; set; }
    public Guid PermissionId { get; set; }
    public Role? Role { get; set; }
    public Permission? Permission { get; set; }
}

public class UserRole
{
    public Guid UserId { get; set; }
    public Guid RoleId { get; set; }
    public PlatformUser? User { get; set; }
    public Role? Role { get; set; }
}

public class DatabaseMapping
{
    public Guid MappingId { get; set; } = Guid.NewGuid();
    public Guid TenantId { get; set; }
    public string IsolationMode { get; set; } = "Shared";
    public string? ConnectionSecretName { get; set; }
    public string? DatabaseName { get; set; }
    public bool IsActive { get; set; } = true;

    public Tenant? Tenant { get; set; }
}

public class Country
{
    public Guid CountryId { get; set; } = Guid.NewGuid();
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}

public class Currency
{
    public Guid CurrencyId { get; set; } = Guid.NewGuid();
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int DecimalPlaces { get; set; } = 2;
}

public class Language
{
    public Guid LanguageId { get; set; } = Guid.NewGuid();
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}

public class FeatureFlag
{
    public Guid FeatureFlagId { get; set; } = Guid.NewGuid();
    public Guid? TenantId { get; set; }
    public string Key { get; set; } = string.Empty;
    public bool Enabled { get; set; }
}

public class Subscription
{
    public Guid SubscriptionId { get; set; } = Guid.NewGuid();
    public Guid TenantId { get; set; }
    public string PlanCode { get; set; } = string.Empty;
    public DateTimeOffset StartsOn { get; set; }
    public DateTimeOffset? EndsOn { get; set; }
    public string Status { get; set; } = "Active";
}

public class SystemConfiguration
{
    public Guid ConfigurationId { get; set; } = Guid.NewGuid();
    public Guid? TenantId { get; set; }
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}
