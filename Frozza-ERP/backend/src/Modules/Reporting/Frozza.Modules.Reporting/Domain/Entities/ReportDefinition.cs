using Frozza.BuildingBlocks.Abstractions;

namespace Frozza.Modules.Reporting.Domain.Entities;

public class ReportDefinition : TenantEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = "Draft";
}
