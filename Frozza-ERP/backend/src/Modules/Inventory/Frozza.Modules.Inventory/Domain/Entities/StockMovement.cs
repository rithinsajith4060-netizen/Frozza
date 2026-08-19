using Frozza.BuildingBlocks.Abstractions;

namespace Frozza.Modules.Inventory.Domain.Entities;

public class StockMovement : TenantEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = "Draft";
}
