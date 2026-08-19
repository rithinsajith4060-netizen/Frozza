using Frozza.BuildingBlocks.Abstractions;

namespace Frozza.Modules.Service.Domain.Entities;

public class ServiceWorkOrder : TenantEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = "Draft";
}
