using Microsoft.AspNetCore.Mvc;
using TaskListApi.DTOs;
using TaskListApi.Services;

namespace TaskListApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost]
    public async Task<ActionResult<UserResponse>> CreateUser([FromBody] CreateUserRequest request)
    {
        if (await _userService.EmailExistsAsync(request.Email))
        {
            return Conflict(new { message = "Email already exists" });
        }

        var user = await _userService.CreateUserAsync(request);
        return StatusCode(201, user);
    }
}
