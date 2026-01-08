using TaskListApi.DTOs;
using TaskListApi.Services;

namespace TaskListApi.Tests;

public class UserServiceTests
{
    [Fact]
    public async Task CreateUserAsync_ValidRequest_CreatesUserAndReturnsResponse()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var service = new UserService(context);
        var request = new CreateUserRequest
        {
            Email = "test@example.com",
            Password = "password123"
        };

        // Act
        var result = await service.CreateUserAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("test@example.com", result.Email);
        Assert.True(result.Id > 0);
    }

    [Fact]
    public async Task CreateUserAsync_NormalizesEmailToLowercase()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var service = new UserService(context);
        var request = new CreateUserRequest
        {
            Email = "TEST@EXAMPLE.COM",
            Password = "password123"
        };

        // Act
        var result = await service.CreateUserAsync(request);

        // Assert
        Assert.Equal("test@example.com", result.Email);
    }

    [Fact]
    public async Task CreateUserAsync_HashesPassword()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var service = new UserService(context);
        var request = new CreateUserRequest
        {
            Email = "test@example.com",
            Password = "password123"
        };

        // Act
        await service.CreateUserAsync(request);

        // Assert
        var user = context.Users.First();
        Assert.NotEqual("password123", user.PasswordHash);
        Assert.True(BCrypt.Net.BCrypt.Verify("password123", user.PasswordHash));
    }

    [Fact]
    public async Task EmailExistsAsync_ExistingEmail_ReturnsTrue()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var service = new UserService(context);
        await service.CreateUserAsync(new CreateUserRequest
        {
            Email = "test@example.com",
            Password = "password123"
        });

        // Act
        var result = await service.EmailExistsAsync("test@example.com");

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task EmailExistsAsync_NonExistingEmail_ReturnsFalse()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var service = new UserService(context);

        // Act
        var result = await service.EmailExistsAsync("nonexistent@example.com");

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task EmailExistsAsync_IsCaseInsensitive()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var service = new UserService(context);
        await service.CreateUserAsync(new CreateUserRequest
        {
            Email = "test@example.com",
            Password = "password123"
        });

        // Act
        var result = await service.EmailExistsAsync("TEST@EXAMPLE.COM");

        // Assert
        Assert.True(result);
    }
}
