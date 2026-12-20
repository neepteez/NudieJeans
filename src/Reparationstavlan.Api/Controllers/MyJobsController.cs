using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Reparationstavlan.Api.Auth;
using Reparationstavlan.Api.Dtos;
using Reparationstavlan.Api.Mapping;
using Reparationstavlan.Domain;
using Reparationstavlan.Infrastructure;

namespace Reparationstavlan.Api.Controllers;

/// <summary>
/// Kundens egna jobb. Kundens id kommer ALLTID från token. Någon annans jobb svarar 404 (MB-1).
/// Kunden ser aldrig interna fält eller kommentarer.
/// </summary>
[ApiController]
[Route("api/me/jobs")]
[Authorize(Roles = Roles.Customer)]
public class MyJobsController : ControllerBase
{
    private readonly AppDbContext _db;

    public MyJobsController(AppDbContext db)
    {
        _db = db;
    }

    // US-1.2: bara mina egna jobb.
    [HttpGet]
    public async Task<ActionResult<List<MyJobListItemDto>>> GetMine()
    {
        var userId = User.GetUserId();
        if (userId is null)
        {
            return Forbid();
        }

        var jobs = await _db.Jobs
            .Where(j => j.CustomerId == userId)
            .OrderByDescending(j => j.CreatedAt)
            .Select(j => new MyJobListItemDto(
                j.Id,
                j.Code,
                j.Status.ToString(),
                j.Station!.Name,
                j.EstimatedReady,
                j.Offer != null && j.Offer.Answer == null))
            .ToListAsync();

        return Ok(jobs);
    }

    // US-1.2 och US-1.3: status, station, klar senast och historik för ETT av mina jobb.
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<MyJobDetailDto>> GetById(Guid id)
    {
        var userId = User.GetUserId();
        if (userId is null)
        {
            return Forbid();
        }

        var job = await LoadMyJobAsync(id, userId.Value);
        if (job is null)
        {
            return NotFound();
        }

        return Ok(ToDetail(job));
    }

    // US-3.2: acceptera eller avböj. Ett besvarat erbjudande kan inte besvaras igen.
    [HttpPost("{id:guid}/offer-answer")]
    public async Task<ActionResult<MyJobDetailDto>> AnswerOffer(Guid id, AnswerOfferRequest request)
    {
        var userId = User.GetUserId();
        if (userId is null)
        {
            return Forbid();
        }

        var job = await LoadMyJobAsync(id, userId.Value);
        if (job is null)
        {
            return NotFound();
        }

        if (job.Offer is null)
        {
            return Problem(title: "Det finns inget erbjudande på det här jobbet.",
                statusCode: StatusCodes.Status409Conflict);
        }

        if (job.Offer.Answer is not null)
        {
            return Problem(title: "Erbjudandet är redan besvarat.",
                statusCode: StatusCodes.Status409Conflict);
        }

        var accept = request.Accept!.Value;
        var now = DateTime.UtcNow;
        job.Offer.Answer = accept ? OfferAnswer.Accepted : OfferAnswer.Declined;
        job.Offer.AnsweredAt = now;

        if (!accept)
        {
            // Avböjer kunden blir status Klar att hämta.
            job.Status = JobStatus.KlarAttHamta;
            job.Version++;
            _db.StatusEvents.Add(new StatusEvent
            {
                Id = Guid.NewGuid(),
                JobId = job.Id,
                Status = JobStatus.KlarAttHamta,
                At = now,
                UserId = userId
            });
        }

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return Problem(title: "Jobbet ändrades av någon annan. Ladda om och försök igen.",
                statusCode: StatusCodes.Status409Conflict);
        }

        return Ok(ToDetail(job));
    }

    // Bara om jobbet tillhör den inloggade kunden. Annars null, som ger 404.
    private Task<RepairJob?> LoadMyJobAsync(Guid id, Guid userId) =>
        _db.Jobs
            .Include(j => j.Station)
            .Include(j => j.StatusEvents)
            .Include(j => j.Offer).ThenInclude(o => o!.DiscountCode)
            .FirstOrDefaultAsync(j => j.Id == id && j.CustomerId == userId);

    private static MyJobDetailDto ToDetail(RepairJob job) => new(
        job.Id,
        job.Code,
        job.Status.ToString(),
        job.Station?.Name ?? "",
        job.Damage,
        job.EstimatedReady,
        job.DateReason,
        JobMapping.ToHistory(job.StatusEvents),
        JobMapping.ToOfferDto(job.Offer),
        JobMapping.ToDiscountDto(job.Offer));
}
