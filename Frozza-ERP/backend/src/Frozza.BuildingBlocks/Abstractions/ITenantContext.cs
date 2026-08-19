namespace Frozza.BuildingBlocks.Abstractions;

public interface ITenantContext
{
    Guid TenantId { get; }
    Guid? CompanyId { get; }
    Guid? UserId { get; }
    bool IsResolved { get; }
}

public interface ICurrentUser
{
    Guid? UserId { get; }
    string? Email { get; }
    IReadOnlyCollection<string> Roles { get; }
    IReadOnlyCollection<string> Permissions { get; }
}
