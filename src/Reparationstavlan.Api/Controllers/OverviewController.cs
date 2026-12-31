using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Reparationstavlan.Api.Auth;
using Reparationstavlan.Api.Dtos;
using Reparationstavlan.Domain;
using Reparationstavlan.Infrastructure;

namespace Reparationstavlan.Api.Controllers;

/// <summary>
/// Huvudkontorets översikt (US-4.1, US-4.2, US-4.5): bara siffror per station och månad.
/// Frågan hämtar aldrig namn eller e-post, så de kan inte läcka.
/// </summary>
[ApiController]
[Route("api/overview")]
[Authorize(Roles = Roles.HQ)]
public class OverviewController : ControllerBase
{
    private readonly AppDbContext _db;

    public OverviewController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<OverviewRowDto>>> Get(
        [FromQuery(Name = "from")] DateOnly? fromDate,
        [FromQuery(Name = "to")] DateOnly? toDate,
        [FromQuery(Name = "type")] string? type)
    {
        if (fromDate is not null && toDate is not null && toDate < fromDate)
        {
            return Problem(title: "Slutdatum kan inte ligga före startdatum.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        StationType? stationType = null;
        if (!string.IsNullOrWhiteSpace(type))
        {
            if (!Enum.TryParse<StationType>(type, ignoreCase: true, out var parsed) || !Enum.IsDefined(parsed))
            {
                return Problem(title: "Okänd stationstyp. Använd Egen eller Partner.",
                    statusCode: StatusCodes.Status400BadRequest);
            }
            stationType = parsed;
        }

        var query = _db.Jobs.AsQueryable();
        if (fromDate is not null)
        {
            var start = fromDate.Value.ToDateTime(TimeOnly.MinValue);
            query = query.Where(j => j.CreatedAt >= start);
        }
        if (toDate is not null)
        {
            var endExclusive = toDate.Value.AddDays(1).ToDateTime(TimeOnly.MinValue);
            query = query.Where(j => j.CreatedAt < endExclusive);
        }
        if (stationType is not null)
        {
            var wanted = stationType.Value;
            query = query.Where(j => j.Station!.Type == wanted);
        }

        var rows = await query
            .Select(j => new
            {
                Station = j.Station!.Name,
                Type = j.Station.Type,
                j.CreatedAt,
                IsOpen = j.ClosedAt == null,
                // En lagning är ett jobb som har haft status Under lagning.
                HadRepair = j.StatusEvents.Any(e => e.Status == JobStatus.UnderLagning),
                // Ett slitet par är ett jobb som fått ett erbjudande, även om kunden tackade nej
                // (då byter jobbet status och skulle annars försvinna ur siffran).
                HadOffer = j.Offer != null
            })
            .ToListAsync();

        var result = rows
            .GroupBy(r => new
            {
                r.Station,
                r.Type,
                Month = r.CreatedAt.ToString("yyyy-MM", CultureInfo.InvariantCulture)
            })
            .Select(g => new OverviewRowDto(
                g.Key.Station,
                g.Key.Type.ToString(),
                g.Key.Month,
                g.Count(),
                g.Count(x => x.HadRepair),
                g.Count(x => x.IsOpen),
                g.Count(x => x.HadOffer)))
            .OrderBy(r => r.Month)
            .ThenBy(r => r.Station)
            .ToList();

        return Ok(result);
    }
}
