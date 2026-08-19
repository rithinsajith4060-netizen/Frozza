using Frozza.BuildingBlocks.Abstractions;

namespace Frozza.Modules.Projects.Domain.Entities;

public class ProjectTask : TenantEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = "Draft";
}
