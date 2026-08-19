using Frozza.BuildingBlocks.Abstractions;

namespace Frozza.Modules.Finance.Domain.Entities;

public class ChartOfAccount : TenantEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = "Draft";
}
