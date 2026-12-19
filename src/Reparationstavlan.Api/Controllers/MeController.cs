using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Reparationstavlan.Api.Auth;

namespace Reparationstavlan.Api.Controllers;

[ApiController]
[Route("api/me")]
[Authorize]
public class MeController : ControllerBase
{
    // Visar vem som är inloggad enligt token. Användbart för frontend (vilken vy ska visas?).
    [HttpGet]
    public IActionResult Get() => Ok(new
    {
        id = User.GetUserId(),
        role = User.FindFirst("role")?.Value,
        stationId = User.GetStationId()
    });
}
