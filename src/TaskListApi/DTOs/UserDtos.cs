using System.ComponentModel.DataAnnotations;

namespace TaskListApi.DTOs;

public record CreateUserRequest
{
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters")]
    public required string Email { get; init; }

    [Required(ErrorMessage = "Password is required")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be between 8 and 100 characters")]
    public required string Password { get; init; }
}

public record UserResponse
{
    public int Id { get; init; }
    public required string Email { get; init; }
    public DateTime CreatedAt { get; init; }
}
