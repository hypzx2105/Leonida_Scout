using LeonidaScoutAPI.DTOs;
using LeonidaScoutAPI.Models;
using LeonidaScoutAPI.Repositories;
using LeonidaScoutAPI.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace LeonidaScoutAPI.Controllers;

[Route("api/v1/auth")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;
    private readonly IPasswordHasher<User> _passwordHasher;

    public AuthController(IUserRepository userRepository, ITokenService tokenService, IPasswordHasher<User> passwordHasher)
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
        _passwordHasher = passwordHasher;
    }

    /// <summary>
    /// Register a new player
    /// </summary>
    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto dto)
    {
        var email = dto.Email.Trim().ToLower();

        if (await _userRepository.EmailExistsAsync(email))
        {
            return Conflict(ErrorDto.Create(StatusCodes.Status409Conflict, "An account with this email already exists."));
        }

        if (await _userRepository.UsernameExistsAsync(dto.Username))
        {
            return Conflict(ErrorDto.Create(StatusCodes.Status409Conflict, "This username is already taken."));
        }

        var user = new User
        {
            Username = dto.Username.Trim(),
            Email = email,
            Role = UserRole.Player
        };
        user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

        await _userRepository.AddAsync(user);

        return CreatedAtAction(nameof(UsersController.GetProfile), "Users",
            new { username = user.Username }, _tokenService.CreateToken(user));
    }

    /// <summary>
    /// Login, returns a JWT
    /// </summary>
    [HttpPost("login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto)
    {
        var user = await _userRepository.GetByEmailAsync(dto.Email.Trim());

        // same message for both so you can't tell if an email is registered
        if (user == null ||
            _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password) == PasswordVerificationResult.Failed)
        {
            return Unauthorized(ErrorDto.Create(StatusCodes.Status401Unauthorized, "Wrong email or password."));
        }

        return _tokenService.CreateToken(user);
    }
}
