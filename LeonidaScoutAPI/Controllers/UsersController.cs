using System.Security.Claims;
using LeonidaScoutAPI.DTOs;
using LeonidaScoutAPI.Repositories;
using LeonidaScoutAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeonidaScoutAPI.Controllers;

[Route("api/v1/users")]
[ApiController]
public class UsersController : ControllerBase
{
    private readonly IUserRepository _userRepository;

    public UsersController(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    /// <summary>
    /// Get my account
    /// </summary>
    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<UserDto>> GetMe()
    {
        // user id is in the token
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user = await _userRepository.GetByIdAsync(userId);

        if (user == null)
        {
            return NotFound(ErrorDto.Create(StatusCodes.Status404NotFound, "This account doesn't exist anymore."));
        }

        return new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            Role = user.Role,
            CreatedAt = user.CreatedAt
        };
    }

    /// <summary>
    /// Get a player's public profile
    /// </summary>
    [HttpGet("{username}")]
    public async Task<ActionResult<ProfileDto>> GetProfile(string username)
    {
        var profile = await _userRepository.GetProfileAsync(username);

        if (profile == null)
        {
            return NotFound(ErrorDto.Create(StatusCodes.Status404NotFound, $"No player called '{username}'."));
        }

        profile.WantedLevel = Reputation.GetWantedLevel(profile.StarsReceived);
        profile.Badge = Reputation.GetBadge(profile.PostCount);

        return profile;
    }
}
