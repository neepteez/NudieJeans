using Reparationstavlan.Api.Dtos;
using Reparationstavlan.Domain;

namespace Reparationstavlan.Api.Mapping;

/// <summary>Gemensam omvandling från entiteter till DTO:er (så att kund och butik ser samma format).</summary>
public static class JobMapping
{
    public static OfferDto? ToOfferDto(Offer? offer) =>
        offer is null ? null : new OfferDto(offer.Reason, offer.Answer?.ToString(), offer.AnsweredAt);

    public static DiscountCodeDto? ToDiscountDto(Offer? offer) =>
        offer?.DiscountCode is { } d ? new DiscountCodeDto(d.Code, d.Percent, d.Expires) : null;

    public static List<StatusEventDto> ToHistory(IEnumerable<StatusEvent> events) =>
        events.OrderBy(e => e.At).Select(e => new StatusEventDto(e.Status.ToString(), e.At)).ToList();
}
