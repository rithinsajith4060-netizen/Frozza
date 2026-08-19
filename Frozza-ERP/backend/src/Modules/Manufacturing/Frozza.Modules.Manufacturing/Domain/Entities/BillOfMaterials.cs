using Frozza.BuildingBlocks.Abstractions;

namespace Frozza.Modules.Manufacturing.Domain.Entities;

public class BillOfMaterials : TenantEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = "Draft";
}
