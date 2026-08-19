using Frozza.BuildingBlocks.Abstractions;

namespace Frozza.Modules.Crm.Domain.Entities;

public class Opportunity : TenantEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = "Draft";
}
