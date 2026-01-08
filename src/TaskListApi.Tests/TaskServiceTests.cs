using TaskListApi.DTOs;
using TaskListApi.Entities;
using TaskListApi.Services;

namespace TaskListApi.Tests;

public class TaskServiceTests
{
    private static async Task<User> CreateTestUser(TaskListApi.Persistence.AppDbContext context)
    {
        var user = new User
        {
            Email = "test@example.com",
            PasswordHash = "hashedpassword",
            CreatedAt = DateTime.UtcNow
        };
        context.Users.Add(user);
        await context.SaveChangesAsync();
        return user;
    }

    [Fact]
    public async Task CreateTaskAsync_ValidRequest_CreatesTask()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var user = await CreateTestUser(context);
        var service = new TaskService(context);
        var request = new CreateTaskRequest { Description = "Test task" };

        // Act
        var result = await service.CreateTaskAsync(user.Id, request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Test task", result.Description);
        Assert.False(result.IsCompleted);
        Assert.True(result.Id > 0);
    }

    [Fact]
    public async Task CreateTaskAsync_SetsCreatedAtToUtcNow()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var user = await CreateTestUser(context);
        var service = new TaskService(context);
        var before = DateTime.UtcNow;

        // Act
        var result = await service.CreateTaskAsync(user.Id, new CreateTaskRequest { Description = "Test" });

        // Assert
        Assert.True(result.CreatedAt >= before);
        Assert.True(result.CreatedAt <= DateTime.UtcNow);
    }

    [Fact]
    public async Task GetUserTasksAsync_ReturnsOnlyUsersTasks()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var user1 = await CreateTestUser(context);
        var user2 = new User { Email = "other@example.com", PasswordHash = "hash", CreatedAt = DateTime.UtcNow };
        context.Users.Add(user2);
        await context.SaveChangesAsync();

        var service = new TaskService(context);
        await service.CreateTaskAsync(user1.Id, new CreateTaskRequest { Description = "User1 Task1" });
        await service.CreateTaskAsync(user1.Id, new CreateTaskRequest { Description = "User1 Task2" });
        await service.CreateTaskAsync(user2.Id, new CreateTaskRequest { Description = "User2 Task1" });

        // Act
        var user1Tasks = await service.GetUserTasksAsync(user1.Id);
        var user2Tasks = await service.GetUserTasksAsync(user2.Id);

        // Assert
        Assert.Equal(2, user1Tasks.Count());
        Assert.Single(user2Tasks);
        Assert.All(user1Tasks, t => Assert.Contains("User1", t.Description));
    }

    [Fact]
    public async Task GetUserTasksAsync_ReturnsTasksOrderedByCreatedAtDescending()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var user = await CreateTestUser(context);
        var service = new TaskService(context);

        await service.CreateTaskAsync(user.Id, new CreateTaskRequest { Description = "First" });
        await service.CreateTaskAsync(user.Id, new CreateTaskRequest { Description = "Second" });
        await service.CreateTaskAsync(user.Id, new CreateTaskRequest { Description = "Third" });

        // Act
        var tasks = (await service.GetUserTasksAsync(user.Id)).ToList();

        // Assert
        Assert.Equal("Third", tasks[0].Description);
        Assert.Equal("Second", tasks[1].Description);
        Assert.Equal("First", tasks[2].Description);
    }

    [Fact]
    public async Task GetUserTasksAsync_NoTasks_ReturnsEmptyList()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var user = await CreateTestUser(context);
        var service = new TaskService(context);

        // Act
        var tasks = await service.GetUserTasksAsync(user.Id);

        // Assert
        Assert.Empty(tasks);
    }

    [Fact]
    public async Task GetTaskByIdAsync_ExistingTask_ReturnsTask()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var user = await CreateTestUser(context);
        var service = new TaskService(context);
        var created = await service.CreateTaskAsync(user.Id, new CreateTaskRequest { Description = "Test" });

        // Act
        var result = await service.GetTaskByIdAsync(user.Id, created.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(created.Id, result.Id);
        Assert.Equal("Test", result.Description);
    }

    [Fact]
    public async Task GetTaskByIdAsync_NonExistingTask_ReturnsNull()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var user = await CreateTestUser(context);
        var service = new TaskService(context);

        // Act
        var result = await service.GetTaskByIdAsync(user.Id, 999);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetTaskByIdAsync_TaskBelongsToOtherUser_ReturnsNull()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var user1 = await CreateTestUser(context);
        var user2 = new User { Email = "other@example.com", PasswordHash = "hash", CreatedAt = DateTime.UtcNow };
        context.Users.Add(user2);
        await context.SaveChangesAsync();

        var service = new TaskService(context);
        var user1Task = await service.CreateTaskAsync(user1.Id, new CreateTaskRequest { Description = "User1's task" });

        // Act - user2 tries to access user1's task
        var result = await service.GetTaskByIdAsync(user2.Id, user1Task.Id);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateTaskAsync_UpdateDescription_UpdatesSuccessfully()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var user = await CreateTestUser(context);
        var service = new TaskService(context);
        var created = await service.CreateTaskAsync(user.Id, new CreateTaskRequest { Description = "Original" });

        // Act
        var result = await service.UpdateTaskAsync(user.Id, created.Id, new UpdateTaskRequest { Description = "Updated" });

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Updated", result.Description);
        Assert.NotNull(result.UpdatedAt);
    }

    [Fact]
    public async Task UpdateTaskAsync_MarkAsCompleted_UpdatesSuccessfully()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var user = await CreateTestUser(context);
        var service = new TaskService(context);
        var created = await service.CreateTaskAsync(user.Id, new CreateTaskRequest { Description = "Test" });

        // Act
        var result = await service.UpdateTaskAsync(user.Id, created.Id, new UpdateTaskRequest { IsCompleted = true });

        // Assert
        Assert.NotNull(result);
        Assert.True(result.IsCompleted);
    }

    [Fact]
    public async Task UpdateTaskAsync_PartialUpdate_OnlyUpdatesProvidedFields()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var user = await CreateTestUser(context);
        var service = new TaskService(context);
        var created = await service.CreateTaskAsync(user.Id, new CreateTaskRequest { Description = "Original" });

        // Act - only update IsCompleted, not Description
        var result = await service.UpdateTaskAsync(user.Id, created.Id, new UpdateTaskRequest { IsCompleted = true });

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Original", result.Description); // unchanged
        Assert.True(result.IsCompleted); // updated
    }

    [Fact]
    public async Task UpdateTaskAsync_NonExistingTask_ReturnsNull()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var user = await CreateTestUser(context);
        var service = new TaskService(context);

        // Act
        var result = await service.UpdateTaskAsync(user.Id, 999, new UpdateTaskRequest { Description = "Updated" });

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateTaskAsync_TaskBelongsToOtherUser_ReturnsNull()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var user1 = await CreateTestUser(context);
        var user2 = new User { Email = "other@example.com", PasswordHash = "hash", CreatedAt = DateTime.UtcNow };
        context.Users.Add(user2);
        await context.SaveChangesAsync();

        var service = new TaskService(context);
        var user1Task = await service.CreateTaskAsync(user1.Id, new CreateTaskRequest { Description = "User1's task" });

        // Act - user2 tries to update user1's task
        var result = await service.UpdateTaskAsync(user2.Id, user1Task.Id, new UpdateTaskRequest { Description = "Hacked" });

        // Assert
        Assert.Null(result);

        // Verify original task is unchanged
        var originalTask = await service.GetTaskByIdAsync(user1.Id, user1Task.Id);
        Assert.Equal("User1's task", originalTask!.Description);
    }

    [Fact]
    public async Task DeleteTaskAsync_ExistingTask_DeletesAndReturnsTrue()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var user = await CreateTestUser(context);
        var service = new TaskService(context);
        var created = await service.CreateTaskAsync(user.Id, new CreateTaskRequest { Description = "To delete" });

        // Act
        var result = await service.DeleteTaskAsync(user.Id, created.Id);

        // Assert
        Assert.True(result);
        var deleted = await service.GetTaskByIdAsync(user.Id, created.Id);
        Assert.Null(deleted);
    }

    [Fact]
    public async Task DeleteTaskAsync_NonExistingTask_ReturnsFalse()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var user = await CreateTestUser(context);
        var service = new TaskService(context);

        // Act
        var result = await service.DeleteTaskAsync(user.Id, 999);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task DeleteTaskAsync_TaskBelongsToOtherUser_ReturnsFalse()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var user1 = await CreateTestUser(context);
        var user2 = new User { Email = "other@example.com", PasswordHash = "hash", CreatedAt = DateTime.UtcNow };
        context.Users.Add(user2);
        await context.SaveChangesAsync();

        var service = new TaskService(context);
        var user1Task = await service.CreateTaskAsync(user1.Id, new CreateTaskRequest { Description = "User1's task" });

        // Act - user2 tries to delete user1's task
        var result = await service.DeleteTaskAsync(user2.Id, user1Task.Id);

        // Assert
        Assert.False(result);

        // Verify task still exists
        var stillExists = await service.GetTaskByIdAsync(user1.Id, user1Task.Id);
        Assert.NotNull(stillExists);
    }
}
