using Frozza.BuildingBlocks.Abstractions;

namespace Frozza.Modules.Pos.Domain.Entities;

public class CashRegister : TenantEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = "Draft";
}
