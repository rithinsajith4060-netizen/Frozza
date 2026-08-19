using Frozza.BuildingBlocks.Abstractions;

namespace Frozza.Platform.MultiTenancy;

public sealed class TenantContext : ITenantContext
{
    public Guid TenantId { get; private set; }
    public Guid? CompanyId { get; private set; }
    public Guid? UserId { get; private set; }
    public bool IsResolved { get; private set; }

    public void Set(Guid tenantId, Guid? companyId, Guid? userId)
    {
        TenantId = tenantId;
        CompanyId = companyId;
        UserId = userId;
        IsResolved = true;
    }
}

public sealed class CurrentUser : ICurrentUser
{
    public Guid? UserId { get; private set; }
    public string? Email { get; private set; }
    public IReadOnlyCollection<string> Roles { get; private set; } = Array.Empty<string>();
    public IReadOnlyCollection<string> Permissions { get; private set; } = Array.Empty<string>();

    public void Set(Guid? userId, string? email, IEnumerable<string> roles, IEnumerable<string> permissions)
    {
        UserId = userId;
        Email = email;
        Roles = roles.ToArray();
        Permissions = permissions.ToArray();
    }
}
