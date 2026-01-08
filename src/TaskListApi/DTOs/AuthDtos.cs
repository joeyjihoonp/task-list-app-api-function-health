using System.ComponentModel.DataAnnotations;

namespace TaskListApi.DTOs;

public record LoginRequest
{
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    public required string Email { get; init; }

    [Required(ErrorMessage = "Password is required")]
    public required string Password { get; init; }
}

public record LoginResponse
{
    public required string Token { get; init; }
    public DateTime ExpiresAt { get; init; }
}
