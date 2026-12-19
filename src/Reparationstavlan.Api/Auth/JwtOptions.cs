namespace Reparationstavlan.Api.Auth;

/// <summary>
/// Inställningar för JWT. Issuer, Audience och ExpiresHours ligger i appsettings.json.
/// Key (hemligheten) ligger ALDRIG i repot: lokalt sätts den med user-secrets,
/// vid driftsättning med miljövariabeln Jwt__Key.
/// </summary>
public class JwtOptions
{
    public string Key { get; set; } = "";
    public string Issuer { get; set; } = "Reparationstavlan";
    public string Audience { get; set; } = "Reparationstavlan";
    public int ExpiresHours { get; set; } = 8;
}
