using Frozza.BuildingBlocks.Abstractions;

namespace Frozza.Modules.Assets.Domain.Entities;

public class MaintenanceSchedule : TenantEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = "Draft";
}
