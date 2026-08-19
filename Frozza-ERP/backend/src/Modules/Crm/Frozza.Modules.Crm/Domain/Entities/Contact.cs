using Frozza.BuildingBlocks.Abstractions;

namespace Frozza.Modules.Crm.Domain.Entities;

public class Contact : TenantEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = "Draft";
}
