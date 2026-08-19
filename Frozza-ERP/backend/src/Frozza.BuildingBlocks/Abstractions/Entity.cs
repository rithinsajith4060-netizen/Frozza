namespace Frozza.BuildingBlocks.Abstractions;

public abstract class Entity
{
    public Guid Id { get; protected set; } = Guid.NewGuid();
}

public abstract class AuditableEntity : Entity
{
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public Guid? CreatedBy { get; set; }
    public DateTimeOffset? ModifiedAt { get; set; }
    public Guid? ModifiedBy { get; set; }
}

public abstract class TenantEntity : AuditableEntity
{
    public Guid TenantId { get; set; }
    public Guid? CompanyId { get; set; }
}
