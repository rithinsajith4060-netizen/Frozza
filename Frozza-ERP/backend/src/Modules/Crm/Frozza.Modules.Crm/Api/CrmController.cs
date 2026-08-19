using Frozza.Modules.Crm.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Frozza.Modules.Crm.Api;

[ApiController]
[Authorize]
[Route("api/crm")]
public class CrmController : ControllerBase
{
    private readonly ICrmModuleService _service;

    public CrmController(ICrmModuleService service)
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
