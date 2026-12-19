namespace Reparationstavlan.Api.Auth;

/// <summary>Rollnamn som används i [Authorize(Roles = ...)]. Matchar enum Role i Domain.</summary>
public static class Roles
{
    public const string Customer = "Customer";
    public const string Store = "Store";
    public const string HQ = "HQ";
}
