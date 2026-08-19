using Frozza.BuildingBlocks.Abstractions;

namespace Frozza.Modules.Hrms.Domain.Entities;

public class LeaveRequest : TenantEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = "Draft";
}
