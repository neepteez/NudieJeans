using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Reparationstavlan.Api.Auth;
using Reparationstavlan.Api.Dtos;
using Reparationstavlan.Domain;
using Reparationstavlan.Infrastructure;
using DomainUser = Reparationstavlan.Domain.User;

namespace Reparationstavlan.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    // Används för att köra en lösenordskontroll även när e-posten inte finns,
    // så att svarstiden inte avslöjar om kontot finns.
    private static readonly string DummyHash =
        new PasswordHasher<DomainUser>().HashPassword(new DomainUser(), "dummy-losenord");

    private const string NeutralLoginError = "Fel e-post eller lösenord.";
    private const string NeutralActivationError = "Aktiveringen misslyckades. Kontrollera e-post och kod.";

    private readonly AppDbContext _db;
    private readonly ITokenService _tokens;
    private readonly PasswordHasher<DomainUser> _hasher = new();

    public AuthController(AppDbContext db, ITokenService tokens)
    {
        _db = db;
        _tokens = tokens;
    }

    [HttpPost("login")]
    [EnableRateLimiting("auth")]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
    {
        // E-post sparas med små bokstäver.
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);

        if (user is null || !user.Active || user.PasswordHash is null)
        {
            _hasher.VerifyHashedPassword(new DomainUser(), DummyHash, request.Password);
            return Problem(title: NeutralLoginError, statusCode: StatusCodes.Status401Unauthorized);
        }

        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed)
        {
            return Problem(title: NeutralLoginError, statusCode: StatusCodes.Status401Unauthorized);
        }

        var token = _tokens.CreateToken(user);
        return Ok(new LoginResponse(token.Token, user.Role.ToString(), user.Name, token.ExpiresAt));
    }

    // US-1.5 och MB-5: kunden aktiverar kontot med engångskoden från butiken och väljer lösenord.
    // Samma neutrala fel oavsett orsak (okänd e-post, fel kod, redan använd kod, utgången kod).
    [HttpPost("activate")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> Activate(ActivateRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var code = request.Code.Trim().ToUpperInvariant();

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email && u.Role == Role.Customer);

        var canActivate = user is not null
                          && !user.Active
                          && user.ActivationCodeHash is not null
                          && user.ActivationExpires > DateTime.UtcNow;

        if (!canActivate)
        {
            _hasher.VerifyHashedPassword(new DomainUser(), DummyHash, code);
            return Problem(title: NeutralActivationError, statusCode: StatusCodes.Status400BadRequest);
        }

        var verify = _hasher.VerifyHashedPassword(user!, user!.ActivationCodeHash!, code);
        if (verify == PasswordVerificationResult.Failed)
        {
            return Problem(title: NeutralActivationError, statusCode: StatusCodes.Status400BadRequest);
        }

        user.PasswordHash = _hasher.HashPassword(user, request.Password);
        user.Active = true;
        // Engångskod: tas bort direkt så att den inte kan användas igen.
        user.ActivationCodeHash = null;
        user.ActivationExpires = null;
        await _db.SaveChangesAsync();

        return Ok(new { message = "Kontot är aktiverat. Du kan nu logga in." });
    }
}
