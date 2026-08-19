using Frozza.BuildingBlocks.Abstractions;

namespace Frozza.Modules.Procurement.Domain.Entities;

public class PurchaseRequisition : TenantEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = "Draft";
}
