using System.ComponentModel.DataAnnotations;

namespace Reparationstavlan.Api.Dtos;

public class LoginRequest
{
    [Required, MaxLength(200)]
    public string Email { get; set; } = "";

    [Required, MaxLength(200)]
    public string Password { get; set; } = "";
}

public record LoginResponse(string Token, string Role, string Name, DateTime ExpiresAt);
