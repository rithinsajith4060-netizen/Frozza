using Frozza.Modules.Inventory.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Frozza.Modules.Inventory.Api;

[ApiController]
[Authorize]
[Route("api/inventory")]
public class InventoryController : ControllerBase
{
    private readonly IInventoryModuleService _service;

    public InventoryController(IInventoryModuleService service)
    {
        _service = service;
    }

    [HttpGet("meta")]
    public IActionResult GetMeta() => Ok(new
    {
        module = _service.ModuleName,
        entities = _service.Entities,
        status = "scaffolded"
    });
}
