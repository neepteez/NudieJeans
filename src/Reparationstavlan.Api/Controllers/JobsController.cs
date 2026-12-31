using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Reparationstavlan.Api.Auth;
using Reparationstavlan.Api.Dtos;
using Reparationstavlan.Api.Mapping;
using Reparationstavlan.Domain;
using Reparationstavlan.Infrastructure;
using DomainUser = Reparationstavlan.Domain.User;

namespace Reparationstavlan.Api.Controllers;

/// <summary>
/// Butikens jobb. Stationen och användaren kommer ALLTID från token, aldrig från anropet.
/// Ett jobb på en annan station svarar 404 (MB-2). Huvudkontoret får 403 här (MB-3).
/// </summary>
[ApiController]
[Route("api/jobs")]
[Authorize(Roles = Roles.Store)]
public class JobsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly PasswordHasher<DomainUser> _hasher = new();

    public JobsController(AppDbContext db)
    {
        _db = db;
    }

    // US-2.1: stationens öppna jobb, äldst "klar senast" först.
    [HttpGet]
    public async Task<ActionResult<List<JobListItemDto>>> GetQueue()
    {
        var stationId = User.GetStationId();
        if (stationId is null)
        {
            return Forbid();
        }

        var jobs = await _db.Jobs
            .Where(j => j.StationId == stationId && j.ClosedAt == null)
            .OrderBy(j => j.EstimatedReady)
            .ThenBy(j => j.Code)
            .Select(j => new JobListItemDto(
                j.Id, j.Code, j.Status.ToString(), j.EstimatedReady, j.Damage, j.Customer!.Name))
            .ToListAsync();

        return Ok(jobs);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<JobDetailDto>> GetById(Guid id)
    {
        var stationId = User.GetStationId();
        if (stationId is null)
        {
            return Forbid();
        }

        var job = await LoadJobAsync(id, stationId.Value);
        if (job is null)
        {
            return NotFound();
        }

        return Ok(ToDetail(job));
    }

    // US-1.1: registrera en inlämning. Ny kund får en aktiveringskod som visas en gång.
    [HttpPost]
    public async Task<ActionResult<CreateJobResponse>> Create(CreateJobRequest request)
    {
        var stationId = User.GetStationId();
        var staffId = User.GetUserId();
        if (stationId is null || staffId is null)
        {
            return Forbid();
        }

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        if (request.EstimatedReady!.Value < today)
        {
            ModelState.AddModelError(nameof(request.EstimatedReady), "Klar senast kan inte ligga bakåt i tiden.");
            return ValidationProblem(ModelState);
        }

        var email = request.CustomerEmail.Trim().ToLowerInvariant();
        var customer = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
        string? activationCode = null;

        if (customer is null)
        {
            activationCode = ActivationCodes.Generate();
            customer = new DomainUser
            {
                Id = Guid.NewGuid(),
                Email = email,
                Name = request.CustomerName.Trim(),
                Role = Role.Customer,
                Active = false,
                ActivationExpires = DateTime.UtcNow.AddDays(14)
            };
            customer.ActivationCodeHash = _hasher.HashPassword(customer, activationCode);
        }
        else if (customer.Role != Role.Customer)
        {
            return Problem(title: "E-postadressen tillhör ett personalkonto.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        var now = DateTime.UtcNow;
        var job = new RepairJob
        {
            Id = Guid.NewGuid(),
            Code = $"NJ-{await NextJobNumberAsync()}",
            Customer = customer,
            CustomerId = customer.Id,
            StationId = stationId.Value,
            Damage = request.Damage.Trim(),
            Status = JobStatus.Inlamnad,
            EstimatedReady = request.EstimatedReady.Value,
            Version = 1,
            CreatedAt = now
        };
        job.StatusEvents.Add(new StatusEvent
        {
            Id = Guid.NewGuid(),
            Status = JobStatus.Inlamnad,
            At = now,
            UserId = staffId
        });

        _db.Jobs.Add(job);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = job.Id },
            new CreateJobResponse(ToDetail(job), activationCode));
    }

    // US-2.2: byt status. Bara tillåtna övergångar, och Hämtad är slutläge.
    [HttpPatch("{id:guid}/status")]
    public async Task<ActionResult<JobDetailDto>> ChangeStatus(Guid id, ChangeStatusRequest request)
    {
        var stationId = User.GetStationId();
        var staffId = User.GetUserId();
        if (stationId is null || staffId is null)
        {
            return Forbid();
        }

        if (!Enum.TryParse<JobStatus>(request.NewStatus, ignoreCase: true, out var newStatus)
            || !Enum.IsDefined(newStatus))
        {
            return Problem(title: "Okänd status.", statusCode: StatusCodes.Status400BadRequest);
        }

        var job = await LoadJobAsync(id, stationId.Value);
        if (job is null)
        {
            return NotFound();
        }

        if (!StatusTransitions.CanChange(job.Status, newStatus))
        {
            return Problem(
                title: $"Det går inte att byta status från {job.Status} till {newStatus}.",
                statusCode: StatusCodes.Status409Conflict);
        }

        var now = DateTime.UtcNow;
        job.Status = newStatus;
        job.Version++; // skydd mot samtidiga ändringar
        if (newStatus == JobStatus.Hamtad)
        {
            job.ClosedAt = now;
        }

        _db.StatusEvents.Add(new StatusEvent
        {
            Id = Guid.NewGuid(),
            JobId = job.Id,
            Status = newStatus,
            At = now,
            UserId = staffId
        });

        return await SaveAndReturnAsync(job);
    }

    // US-3.1: markera ett INLÄMNAT par som för slitet. Kunden får ett erbjudande.
    [HttpPost("{id:guid}/offer")]
    public async Task<ActionResult<JobDetailDto>> CreateOffer(Guid id, CreateOfferRequest request)
    {
        var stationId = User.GetStationId();
        var staffId = User.GetUserId();
        if (stationId is null || staffId is null)
        {
            return Forbid();
        }

        var job = await LoadJobAsync(id, stationId.Value);
        if (job is null)
        {
            return NotFound();
        }

        if (job.Status != JobStatus.Inlamnad || job.Offer is not null)
        {
            return Problem(
                title: "Bara ett inlämnat jobb utan erbjudande kan markeras som för slitet.",
                statusCode: StatusCodes.Status409Conflict);
        }

        var now = DateTime.UtcNow;
        var offer = new Offer
        {
            Id = Guid.NewGuid(),
            JobId = job.Id,
            Reason = request.Reason.Trim()
        };
        _db.Offers.Add(offer);
        job.Offer = offer;

        job.Status = JobStatus.ForSliten;
        job.Version++;
        _db.StatusEvents.Add(new StatusEvent
        {
            Id = Guid.NewGuid(),
            JobId = job.Id,
            Status = JobStatus.ForSliten,
            At = now,
            UserId = staffId
        });

        return await SaveAndReturnAsync(job);
    }

    // US-3.3 och MB-4: när kunden accepterat bekräftar butiken, och EN rabattkod skapas.
    // Anropas bekräftelsen igen skapas ingen ny kod.
    [HttpPost("{id:guid}/offer/confirm")]
    public async Task<ActionResult<JobDetailDto>> ConfirmOffer(Guid id)
    {
        var stationId = User.GetStationId();
        if (stationId is null)
        {
            return Forbid();
        }

        var job = await LoadJobAsync(id, stationId.Value);
        if (job is null)
        {
            return NotFound();
        }

        if (job.Offer is null || job.Offer.Answer != OfferAnswer.Accepted)
        {
            return Problem(title: "Kunden har inte accepterat något erbjudande.",
                statusCode: StatusCodes.Status409Conflict);
        }

        if (job.Offer.DiscountCode is not null)
        {
            return Ok(ToDetail(job));
        }

        var discount = new DiscountCode
        {
            Id = Guid.NewGuid(),
            OfferId = job.Offer.Id,
            Code = "RAB-" + ActivationCodes.Generate(),
            Percent = 20,
            Expires = DateOnly.FromDateTime(DateTime.UtcNow).AddMonths(6)
        };
        _db.DiscountCodes.Add(discount);
        job.Offer.DiscountCode = discount;
        job.ClosedAt = DateTime.UtcNow;
        job.Version++;

        return await SaveAndReturnAsync(job);
    }

    // US-1.5: en kund som tappat sin aktiveringskod kan få en ny av butiken.
    // Den gamla koden slutar gälla. Bara kunder som inte aktiverat kontot kan få en ny kod,
    // och bara butiken på stationen där jobbet ligger (annars 404).
    [HttpPost("{id:guid}/customer/activation-code")]
    public async Task<ActionResult<NewActivationCodeResponse>> NewActivationCode(Guid id)
    {
        var stationId = User.GetStationId();
        if (stationId is null)
        {
            return Forbid();
        }

        var job = await LoadJobAsync(id, stationId.Value);
        if (job?.Customer is null)
        {
            return NotFound();
        }

        var customer = job.Customer;
        if (customer.Active)
        {
            return Problem(title: "Kunden har redan ett aktiverat konto.",
                statusCode: StatusCodes.Status409Conflict);
        }

        var code = ActivationCodes.Generate();
        customer.ActivationCodeHash = _hasher.HashPassword(customer, code);
        customer.ActivationExpires = DateTime.UtcNow.AddDays(14);
        await _db.SaveChangesAsync();

        return Ok(new NewActivationCodeResponse(code, customer.ActivationExpires.Value));
    }

    private async Task<ActionResult<JobDetailDto>> SaveAndReturnAsync(RepairJob job)
    {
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

    // Hämtar bara jobb på den egna stationen. Annars null, som ger 404.
    private Task<RepairJob?> LoadJobAsync(Guid id, Guid stationId) =>
        _db.Jobs
            .Include(j => j.Customer)
            .Include(j => j.StatusEvents)
            .Include(j => j.Offer).ThenInclude(o => o!.DiscountCode)
            .FirstOrDefaultAsync(j => j.Id == id && j.StationId == stationId);

    private async Task<int> NextJobNumberAsync()
    {
        var codes = await _db.Jobs.Select(j => j.Code).ToListAsync();
        var max = codes
            .Select(c => c.Length > 3 && int.TryParse(c[3..], out var n) ? n : 0)
            .DefaultIfEmpty(1000)
            .Max();
        return max + 1;
    }

    private static JobDetailDto ToDetail(RepairJob job) => new(
        job.Id,
        job.Code,
        job.Status.ToString(),
        job.Damage,
        job.EstimatedReady,
        job.DateReason,
        job.Customer?.Name ?? "",
        job.Customer?.Email ?? "",
        job.CreatedAt,
        JobMapping.ToHistory(job.StatusEvents),
        JobMapping.ToOfferDto(job.Offer),
        job.Offer?.DiscountCode is not null,
        job.Customer?.Active ?? true);
}
