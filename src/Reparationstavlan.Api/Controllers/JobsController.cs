using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Reparationstavlan.Api.Auth;
using Reparationstavlan.Api.Dtos;
using Reparationstavlan.Infrastructure;

namespace Reparationstavlan.Api.Controllers;

[ApiController]
[Route("api/jobs")]
[Authorize(Roles = Roles.Store)]
public class JobsController : ControllerBase
{
    private readonly AppDbContext _db;

    public JobsController(AppDbContext db)
    {
        _db = db;
    }

    // Första versionen: butikens jobb på SIN station. Stationen kommer från token, aldrig från anropet.
    // Byggs ut i US-2.1 (kö med filter).
    [HttpGet]
    public async Task<ActionResult<List<JobListItemDto>>> GetAll()
    {
        var stationId = User.GetStationId();
        if (stationId is null)
        {
            return Forbid();
        }

        var jobs = await _db.Jobs
            .Where(j => j.StationId == stationId)
            .OrderBy(j => j.Code)
            .Select(j => new JobListItemDto(j.Id, j.Code, j.Status.ToString(), j.EstimatedReady))
            .ToListAsync();

        return Ok(jobs);
    }
}
