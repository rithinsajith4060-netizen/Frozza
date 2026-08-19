using Frozza.Modules.Pos.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Frozza.Modules.Pos.Api;

[ApiController]
[Authorize]
[Route("api/pos")]
public class PosController : ControllerBase
{
    private readonly IPosModuleService _service;

    public PosController(IPosModuleService service)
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
