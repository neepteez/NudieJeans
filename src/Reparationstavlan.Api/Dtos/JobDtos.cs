using System.ComponentModel.DataAnnotations;

namespace Reparationstavlan.Api.Dtos;

public record JobListItemDto(
    Guid Id, string Code, string Status, DateOnly EstimatedReady, string Damage, string CustomerName);

public record StatusEventDto(string Status, DateTime At);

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
    List<StatusEventDto> History);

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
