using Frozza.Modules.Manufacturing.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Frozza.Modules.Manufacturing.Api;

[ApiController]
[Authorize]
[Route("api/manufacturing")]
public class ManufacturingController : ControllerBase
{
    private readonly IManufacturingModuleService _service;

    public ManufacturingController(IManufacturingModuleService service)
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
