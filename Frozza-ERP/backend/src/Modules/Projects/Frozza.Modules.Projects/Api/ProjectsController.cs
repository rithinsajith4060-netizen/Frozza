using Frozza.Modules.Projects.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Frozza.Modules.Projects.Api;

[ApiController]
[Authorize]
[Route("api/projects")]
public class ProjectsController : ControllerBase
{
    private readonly IProjectsModuleService _service;

    public ProjectsController(IProjectsModuleService service)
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
