using Microsoft.EntityFrameworkCore;
using TaskListApi.Persistence;
using TaskListApi.DTOs;
using TaskListApi.Entities;

namespace TaskListApi.Services;

public interface ITaskService
{
    Task<TaskResponse> CreateTaskAsync(int userId, CreateTaskRequest request);
    Task<IEnumerable<TaskResponse>> GetUserTasksAsync(int userId);
    Task<TaskResponse?> GetTaskByIdAsync(int userId, int taskId);
    Task<TaskResponse?> UpdateTaskAsync(int userId, int taskId, UpdateTaskRequest request);
    Task<bool> DeleteTaskAsync(int userId, int taskId);
}

public class TaskService : ITaskService
{
    private readonly AppDbContext _context;

    public TaskService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<TaskResponse> CreateTaskAsync(int userId, CreateTaskRequest request)
    {
        var task = new TaskItem
        {
            Description = request.Description,
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow,
            UserId = userId
        };

        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();

        return MapToResponse(task);
    }

    public async Task<IEnumerable<TaskResponse>> GetUserTasksAsync(int userId)
    {
        var tasks = await _context.Tasks
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();

        return tasks.Select(MapToResponse);
    }

    public async Task<TaskResponse?> GetTaskByIdAsync(int userId, int taskId)
    {
        var task = await _context.Tasks
            .FirstOrDefaultAsync(t => t.Id == taskId && t.UserId == userId);

        return task is null ? null : MapToResponse(task);
    }

    public async Task<TaskResponse?> UpdateTaskAsync(int userId, int taskId, UpdateTaskRequest request)
    {
        var task = await _context.Tasks
            .FirstOrDefaultAsync(t => t.Id == taskId && t.UserId == userId);

        if (task is null)
        {
            return null;
        }

        if (request.Description is not null)
        {
            task.Description = request.Description;
        }

        if (request.IsCompleted.HasValue)
        {
            task.IsCompleted = request.IsCompleted.Value;
        }

        task.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return MapToResponse(task);
    }

    public async Task<bool> DeleteTaskAsync(int userId, int taskId)
    {
        var task = await _context.Tasks
            .FirstOrDefaultAsync(t => t.Id == taskId && t.UserId == userId);

        if (task is null)
        {
            return false;
        }

        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();

        return true;
    }

    private static TaskResponse MapToResponse(TaskItem task)
    {
        return new TaskResponse
        {
            Id = task.Id,
            Description = task.Description,
            IsCompleted = task.IsCompleted,
            CreatedAt = task.CreatedAt,
            UpdatedAt = task.UpdatedAt
        };
    }
}
