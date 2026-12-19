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

public class ActivateRequest
{
    [Required, MaxLength(200)]
    public string Email { get; set; } = "";

    [Required, MaxLength(32)]
    public string Code { get; set; } = "";

    [Required, MinLength(8), MaxLength(200)]
    public string Password { get; set; } = "";
}
