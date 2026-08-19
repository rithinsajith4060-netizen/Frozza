using Frozza.Modules.Quality.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Frozza.Modules.Quality.Api;

[ApiController]
[Authorize]
[Route("api/quality")]
public class QualityController : ControllerBase
{
    private readonly IQualityModuleService _service;

    public QualityController(IQualityModuleService service)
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
