using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagerAPI.Core.DTOs;
using TaskManagerAPI.Core.Interfaces;

namespace TaskManagerAPI.API.Controllers;

[ApiController]
[Route("api/users")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserRepository _userRepository;

    public UsersController(IUserRepository userRepository)
    {

        _userRepository = userRepository;
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetMe()
    {
        var userId = GetUserId();
        var user = await _userRepository.GetByIdAsync(userId);

        if (user is null)
            throw new KeyNotFoundException("User not find");

        return Ok(new UserDto
        {
            Id = user.Id,
            Email = user.Email,
            Username = user.Username,
            Role = user.Role.ToString(),
            CreatedAt = user.CreatedAt
        });
    }

    [HttpPut("me")]
    public async Task<IActionResult> UpdateMe([FromBody] UpdateUserRequestDto request)
    {
        var userId = GetUserId();
        var user = await _userRepository.GetByIdAsync(userId);

        if (user is null)
            throw new KeyNotFoundException("User not find");

        user.Username = request.Username;

        if (!string.IsNullOrEmpty(request.NewPassword))
        {
            if (!BCrypt.Net.BCrypt.Verify(request.CurrentPassword, user.PasswordHas))
                throw new UnauthorizedAccessException("Current passwod must to be correct");

            user.PasswordHas = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
        }

        var update = await _userRepository.UpdateAsync(user);

        return Ok(new UserDto
        {
            Id = update.Id,
            Email = update.Email,
            Username = update.Username,
            Role = update.Role.ToString(),
            CreatedAt = update.CreatedAt
        });

    }

    private Guid GetUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");

        if (claim is null)
        {
            throw new UnauthorizedAccessException("Token not valid");
        }

        return Guid.Parse(claim.Value);
    }
}