namespace Reparationstavlan.Api.Dtos;

public record JobListItemDto(Guid Id, string Code, string Status, DateOnly EstimatedReady);
