using System.Security.Claims;

namespace Reparationstavlan.Api.Auth;

public static class ClaimsPrincipalExtensions
{
    public static Guid? GetUserId(this ClaimsPrincipal principal) =>
        Guid.TryParse(principal.FindFirst("sub")?.Value, out var id) ? (Guid?)id : null;

    public static Guid? GetStationId(this ClaimsPrincipal principal) =>
        Guid.TryParse(principal.FindFirst("station")?.Value, out var id) ? (Guid?)id : null;
}
