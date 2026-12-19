using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Reparationstavlan.Api.Auth;
using Reparationstavlan.Api.Dtos;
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

    private const string NeutralError = "Fel e-post eller lösenord.";

    private readonly AppDbContext _db;
    private readonly ITokenService _tokens;
    private readonly PasswordHasher<DomainUser> _hasher = new();

    public AuthController(AppDbContext db, ITokenService tokens)
    {
        _db = db;
        _tokens = tokens;
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
    {
        // E-post sparas med små bokstäver i testdatan.
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);

        if (user is null || !user.Active || user.PasswordHash is null)
        {
            _hasher.VerifyHashedPassword(new DomainUser(), DummyHash, request.Password);
            return Unauthorized401();
        }

        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed)
        {
            return Unauthorized401();
        }

        var token = _tokens.CreateToken(user);
        return Ok(new LoginResponse(token.Token, user.Role.ToString(), user.Name, token.ExpiresAt));
    }

    // Samma neutrala svar oavsett om e-posten saknas, kontot är inaktivt eller lösenordet är fel.
    private ObjectResult Unauthorized401() =>
        Problem(title: NeutralError, statusCode: StatusCodes.Status401Unauthorized);
}
