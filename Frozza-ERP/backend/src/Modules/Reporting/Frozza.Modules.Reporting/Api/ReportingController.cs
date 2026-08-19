using Frozza.Modules.Reporting.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Frozza.Modules.Reporting.Api;

[ApiController]
[Authorize]
[Route("api/reports")]
public class ReportingController : ControllerBase
{
    private readonly IReportingModuleService _service;

    public ReportingController(IReportingModuleService service)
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
