using Frozza.Modules.Hrms.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Frozza.Modules.Hrms.Api;

[ApiController]
[Authorize]
[Route("api/hrms")]
public class HrmsController : ControllerBase
{
    private readonly IHrmsModuleService _service;

    public HrmsController(IHrmsModuleService service)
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
