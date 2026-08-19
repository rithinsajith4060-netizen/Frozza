using Frozza.Modules.Service.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Frozza.Modules.Service.Api;

[ApiController]
[Authorize]
[Route("api/service")]
public class ServiceController : ControllerBase
{
    private readonly IServiceModuleService _service;

    public ServiceController(IServiceModuleService service)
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
