namespace TaskListApi.Entities;

public class User
{
    public int Id { get; set; }

    public required string Email { get; set; }

    public required string PasswordHash { get; set; }

    public DateTime CreatedAt { get; set; }

    // Navigation property
    public ICollection<TaskItem> Tasks { get; set; } = [];
}
