using Microsoft.AspNetCore.Mvc;

namespace ProfesiJemaat.Api.Common;

[ApiController]
[Route("api/health")]
public sealed class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Content("ok");
}
