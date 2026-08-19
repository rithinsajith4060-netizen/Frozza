using Frozza.BuildingBlocks.Abstractions;

namespace Frozza.Modules.Quality.Domain.Entities;

public class NonConformance : TenantEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = "Draft";
}
