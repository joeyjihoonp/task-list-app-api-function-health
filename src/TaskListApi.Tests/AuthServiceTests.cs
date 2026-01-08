using Microsoft.Extensions.Configuration;
using TaskListApi.DTOs;
using TaskListApi.Entities;
using TaskListApi.Services;

namespace TaskListApi.Tests;

public class AuthServiceTests
{
    private static IConfiguration CreateTestConfiguration()
    {
        var configData = new Dictionary<string, string?>
        {
            { "Jwt:Key", "TestSecretKeyThatIsAtLeast32CharactersLong!" },
            { "Jwt:Issuer", "TestIssuer" },
            { "Jwt:Audience", "TestAudience" },
            { "Jwt:ExpirationMinutes", "60" }
        };

        return new ConfigurationBuilder()
            .AddInMemoryCollection(configData)
            .Build();
    }

    private static async Task<User> CreateTestUser(TaskListApi.Persistence.AppDbContext context, string email, string password)
    {
        var user = new User
        {
            Email = email.ToLowerInvariant(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            CreatedAt = DateTime.UtcNow
        };
        context.Users.Add(user);
        await context.SaveChangesAsync();
        return user;
    }

    [Fact]
    public async Task LoginAsync_ValidCredentials_ReturnsToken()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var configuration = CreateTestConfiguration();
        var service = new AuthService(context, configuration);
        await CreateTestUser(context, "test@example.com", "password123");

        var request = new LoginRequest
        {
            Email = "test@example.com",
            Password = "password123"
        };

        // Act
        var result = await service.LoginAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result.Token);
        Assert.True(result.ExpiresAt > DateTime.UtcNow);
    }

    [Fact]
    public async Task LoginAsync_InvalidPassword_ReturnsNull()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var configuration = CreateTestConfiguration();
        var service = new AuthService(context, configuration);
        await CreateTestUser(context, "test@example.com", "password123");

        var request = new LoginRequest
        {
            Email = "test@example.com",
            Password = "wrongpassword"
        };

        // Act
        var result = await service.LoginAsync(request);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task LoginAsync_NonExistentUser_ReturnsNull()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var configuration = CreateTestConfiguration();
        var service = new AuthService(context, configuration);

        var request = new LoginRequest
        {
            Email = "nonexistent@example.com",
            Password = "password123"
        };

        // Act
        var result = await service.LoginAsync(request);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task LoginAsync_EmailIsCaseInsensitive()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var configuration = CreateTestConfiguration();
        var service = new AuthService(context, configuration);
        await CreateTestUser(context, "test@example.com", "password123");

        var request = new LoginRequest
        {
            Email = "TEST@EXAMPLE.COM",
            Password = "password123"
        };

        // Act
        var result = await service.LoginAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result.Token);
    }

    [Fact]
    public async Task LoginAsync_TokenContainsValidJwtFormat()
    {
        // Arrange
        using var context = TestDbContextFactory.Create();
        var configuration = CreateTestConfiguration();
        var service = new AuthService(context, configuration);
        await CreateTestUser(context, "test@example.com", "password123");

        var request = new LoginRequest
        {
            Email = "test@example.com",
            Password = "password123"
        };

        // Act
        var result = await service.LoginAsync(request);

        // Assert
        Assert.NotNull(result);
        // JWT format: header.payload.signature (3 parts separated by dots)
        var parts = result.Token.Split('.');
        Assert.Equal(3, parts.Length);
    }
}
