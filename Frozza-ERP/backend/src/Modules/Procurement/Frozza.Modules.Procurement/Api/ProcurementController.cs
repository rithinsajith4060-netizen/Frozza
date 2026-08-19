using Frozza.Modules.Procurement.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Frozza.Modules.Procurement.Api;

[ApiController]
[Authorize]
[Route("api/procurement")]
public class ProcurementController : ControllerBase
{
    private readonly IProcurementModuleService _service;

    public ProcurementController(IProcurementModuleService service)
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
