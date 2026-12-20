using System.ComponentModel.DataAnnotations;

namespace Reparationstavlan.Api.Dtos;

public record JobListItemDto(
    Guid Id, string Code, string Status, DateOnly EstimatedReady, string Damage, string CustomerName);

public record StatusEventDto(string Status, DateTime At);

public record OfferDto(string Reason, string? Answer, DateTime? AnsweredAt);

public record DiscountCodeDto(string Code, int Percent, DateOnly Expires);

// Butikens vy av ett jobb (innehåller kunduppgifter).
public record JobDetailDto(
    Guid Id,
    string Code,
    string Status,
    string Damage,
    DateOnly EstimatedReady,
    string? DateReason,
    string CustomerName,
    string CustomerEmail,
    DateTime CreatedAt,
    List<StatusEventDto> History,
    OfferDto? Offer = null,
    DiscountCodeDto? DiscountCode = null);

public class CreateJobRequest
{
    [Required, EmailAddress, MaxLength(200)]
    public string CustomerEmail { get; set; } = "";

    [Required, MaxLength(100)]
    public string CustomerName { get; set; } = "";

    [Required, MaxLength(500)]
    public string Damage { get; set; } = "";

    // "Klar senast" är obligatorisk (US-1.1).
    [Required]
    public DateOnly? EstimatedReady { get; set; }
}

// ActivationCode är bara ifylld när en NY kund skapades. Den visas en gång för butiken.
public record CreateJobResponse(JobDetailDto Job, string? ActivationCode);

public class ChangeStatusRequest
{
    [Required]
    public string NewStatus { get; set; } = "";
}

public class CreateOfferRequest
{
    [Required, MaxLength(500)]
    public string Reason { get; set; } = "";
}

// Kundens vy: inga interna fält och inga kunduppgifter om andra.
public record MyJobListItemDto(
    Guid Id, string Code, string Status, string Station, DateOnly EstimatedReady, bool OfferAwaitsAnswer);

public record MyJobDetailDto(
    Guid Id,
    string Code,
    string Status,
    string Station,
    string Damage,
    DateOnly EstimatedReady,
    string? DateReason,
    List<StatusEventDto> History,
    OfferDto? Offer,
    DiscountCodeDto? DiscountCode);

public class AnswerOfferRequest
{
    [Required]
    public bool? Accept { get; set; }
}

// Huvudkontorets översikt: bara siffror, aldrig namn eller e-post.
public record OverviewRowDto(
    string Station, string StationType, string Month, int Total, int Open, int WornOut);
