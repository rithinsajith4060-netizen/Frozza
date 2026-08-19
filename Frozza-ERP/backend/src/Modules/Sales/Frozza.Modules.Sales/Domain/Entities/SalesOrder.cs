using Frozza.BuildingBlocks.Abstractions;

namespace Frozza.Modules.Sales.Domain.Entities;

public class SalesOrder : TenantEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = "Draft";
}
