using System.ComponentModel.DataAnnotations;

namespace TaskListApi.DTOs;

public record CreateTaskRequest
{
    [Required(ErrorMessage = "Description is required")]
    [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
    public required string Description { get; init; }
}

public record UpdateTaskRequest
{
    [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
    public string? Description { get; init; }

    public bool? IsCompleted { get; init; }
}

public record TaskResponse
{
    public int Id { get; init; }
    public required string Description { get; init; }
    public bool IsCompleted { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
}
