using Frozza.Modules.Assets.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Frozza.Modules.Assets.Api;

[ApiController]
[Authorize]
[Route("api/assets")]
public class AssetsController : ControllerBase
{
    private readonly IAssetsModuleService _service;

    public AssetsController(IAssetsModuleService service)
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
