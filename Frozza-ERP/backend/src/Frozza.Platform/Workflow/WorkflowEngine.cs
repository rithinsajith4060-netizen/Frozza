using Frozza.BuildingBlocks.Abstractions;

namespace Frozza.Platform.Workflow;

public enum WorkflowInstanceStatus
{
    Pending = 0,
    InProgress = 1,
    Approved = 2,
    Rejected = 3,
    Cancelled = 4
}

public class WorkflowDefinition
{
    public Guid WorkflowDefinitionId { get; set; } = Guid.NewGuid();
    public Guid TenantId { get; set; }
    public string Module { get; set; } = string.Empty;
    public string EntityType { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public string RulesJson { get; set; } = "[]"; // approval matrix / conditions
}

public class WorkflowInstance
{
    public Guid WorkflowInstanceId { get; set; } = Guid.NewGuid();
    public Guid WorkflowDefinitionId { get; set; }
    public Guid TenantId { get; set; }
    public Guid? CompanyId { get; set; }
    public string EntityType { get; set; } = string.Empty;
    public string EntityId { get; set; } = string.Empty;
    public WorkflowInstanceStatus Status { get; set; } = WorkflowInstanceStatus.Pending;
    public int CurrentStep { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? CompletedAt { get; set; }
}

public class WorkflowStepDecision
{
    public Guid DecisionId { get; set; } = Guid.NewGuid();
    public Guid WorkflowInstanceId { get; set; }
    public int StepNumber { get; set; }
    public Guid? ApproverUserId { get; set; }
    public string Decision { get; set; } = string.Empty; // Approved | Rejected
    public string? Comments { get; set; }
    public DateTimeOffset DecidedAt { get; set; } = DateTimeOffset.UtcNow;
}

public interface IWorkflowEngine
{
    Task<WorkflowInstance> StartAsync(string module, string entityType, string entityId, decimal? amount = null, CancellationToken cancellationToken = default);
    Task<WorkflowInstance> ApproveAsync(Guid instanceId, string? comments = null, CancellationToken cancellationToken = default);
    Task<WorkflowInstance> RejectAsync(Guid instanceId, string? comments = null, CancellationToken cancellationToken = default);
}

/// <summary>
/// Lightweight in-memory/rules workflow engine skeleton.
/// Replace RulesJson evaluation with a full designer + escalation later.
/// </summary>
public sealed class WorkflowEngine : IWorkflowEngine
{
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;
    private static readonly List<WorkflowDefinition> Definitions = new();
    private static readonly List<WorkflowInstance> Instances = new();
    private static readonly List<WorkflowStepDecision> Decisions = new();
    private static readonly object Sync = new();

    public WorkflowEngine(ITenantContext tenantContext, ICurrentUser currentUser)
    {
        _tenantContext = tenantContext;
        _currentUser = currentUser;
    }

    public Task<WorkflowInstance> StartAsync(string module, string entityType, string entityId, decimal? amount = null, CancellationToken cancellationToken = default)
    {
        EnsureDefaultDefinition(module, entityType);

        WorkflowDefinition definition;
        lock (Sync)
        {
            definition = Definitions.First(d =>
                d.TenantId == _tenantContext.TenantId &&
                d.Module == module &&
                d.EntityType == entityType &&
                d.IsActive);
        }

        var steps = ResolveStepCount(amount);
        var instance = new WorkflowInstance
        {
            WorkflowDefinitionId = definition.WorkflowDefinitionId,
            TenantId = _tenantContext.TenantId,
            CompanyId = _tenantContext.CompanyId,
            EntityType = entityType,
            EntityId = entityId,
            Status = steps == 0 ? WorkflowInstanceStatus.Approved : WorkflowInstanceStatus.InProgress,
            CurrentStep = steps == 0 ? 0 : 1,
            CompletedAt = steps == 0 ? DateTimeOffset.UtcNow : null
        };

        lock (Sync)
        {
            Instances.Add(instance);
        }

        return Task.FromResult(instance);
    }

    public Task<WorkflowInstance> ApproveAsync(Guid instanceId, string? comments = null, CancellationToken cancellationToken = default)
    {
        return DecideAsync(instanceId, "Approved", comments);
    }

    public Task<WorkflowInstance> RejectAsync(Guid instanceId, string? comments = null, CancellationToken cancellationToken = default)
    {
        return DecideAsync(instanceId, "Rejected", comments);
    }

    private Task<WorkflowInstance> DecideAsync(Guid instanceId, string decision, string? comments)
    {
        WorkflowInstance instance;
        lock (Sync)
        {
            instance = Instances.First(i => i.WorkflowInstanceId == instanceId && i.TenantId == _tenantContext.TenantId);
            Decisions.Add(new WorkflowStepDecision
            {
                WorkflowInstanceId = instanceId,
                StepNumber = instance.CurrentStep,
                ApproverUserId = _currentUser.UserId,
                Decision = decision,
                Comments = comments
            });

            if (decision == "Rejected")
            {
                instance.Status = WorkflowInstanceStatus.Rejected;
                instance.CompletedAt = DateTimeOffset.UtcNow;
            }
            else
            {
                // Simple 2-step progression for amounts > threshold; otherwise complete.
                if (instance.CurrentStep >= 2)
                {
                    instance.Status = WorkflowInstanceStatus.Approved;
                    instance.CompletedAt = DateTimeOffset.UtcNow;
                }
                else
                {
                    instance.CurrentStep += 1;
                    if (instance.CurrentStep > 2)
                    {
                        instance.Status = WorkflowInstanceStatus.Approved;
                        instance.CompletedAt = DateTimeOffset.UtcNow;
                    }
                }
            }
        }

        return Task.FromResult(instance);
    }

    private void EnsureDefaultDefinition(string module, string entityType)
    {
        lock (Sync)
        {
            if (Definitions.Any(d => d.TenantId == _tenantContext.TenantId && d.Module == module && d.EntityType == entityType))
            {
                return;
            }

            Definitions.Add(new WorkflowDefinition
            {
                TenantId = _tenantContext.TenantId,
                Module = module,
                EntityType = entityType,
                Name = $"{module}-{entityType}-Default",
                RulesJson = """[{"maxAmount":1000,"steps":1},{"maxAmount":50000,"steps":2},{"maxAmount":null,"steps":3}]"""
            });
        }
    }

    private static int ResolveStepCount(decimal? amount)
    {
        if (amount is null || amount < 1000) return 1;
        if (amount < 50000) return 2;
        return 3;
    }
}
