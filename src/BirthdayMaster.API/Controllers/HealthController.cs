using Microsoft.AspNetCore.Mvc;

namespace BirthdayMaster.API.Controllers;

[Route("api/[controller]")]
[Tags("Health")]
public class HealthController : ApiControllerBase
{
    /// <summary>Simple liveness check for load balancers and ops.</summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult Get() =>
        Ok(new { status = "ok", timestampUtc = DateTime.UtcNow });
}
