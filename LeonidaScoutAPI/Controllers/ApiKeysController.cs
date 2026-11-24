using System.Security.Claims;
using LeonidaScoutAPI.DTOs;
using LeonidaScoutAPI.Models;
using LeonidaScoutAPI.Repositories;
using LeonidaScoutAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeonidaScoutAPI.Controllers;

// managing keys needs the JWT, a key can't make more keys
[Route("api/v1/api-keys")]
[ApiController]
[Authorize]
[ProducesResponseType(typeof(ErrorDto), StatusCodes.Status401Unauthorized)]
public class ApiKeysController : ControllerBase
{
    private const int MaxActiveKeys = 5;

    private readonly IApiKeyRepository _apiKeyRepository;

    public ApiKeysController(IApiKeyRepository apiKeyRepository)
    {
        _apiKeyRepository = apiKeyRepository;
    }

    /// <summary>
    /// Create an API key (the full key is only shown here)
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(NewApiKeyDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<NewApiKeyDto>> CreateKey(CreateApiKeyDto dto)
    {
        var userId = GetUserId();

        if (await _apiKeyRepository.CountActiveAsync(userId) >= MaxActiveKeys)
        {
            return BadRequest(ErrorDto.Create(StatusCodes.Status400BadRequest,
                $"You can only have {MaxActiveKeys} active keys. Revoke one first."));
        }

        var key = ApiKeyGenerator.NewKey();

        var apiKey = new ApiKey
        {
            Name = dto.Name.Trim(),
            KeyHash = ApiKeyGenerator.Hash(key),
            Prefix = key.Substring(0, 9),
            UserId = userId
        };

        await _apiKeyRepository.AddAsync(apiKey);

        // only the hash is saved, so this is the only time the key can be seen
        return CreatedAtAction(nameof(GetKeys), new NewApiKeyDto
        {
            Id = apiKey.Id,
            Name = apiKey.Name,
            Key = key,
            CreatedAt = apiKey.CreatedAt
        });
    }

    /// <summary>
    /// Get my API keys
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ApiKeyDto>>> GetKeys()
    {
        var keys = await _apiKeyRepository.GetForUserAsync(GetUserId());

        return keys.Select(k => new ApiKeyDto
        {
            Id = k.Id,
            Name = k.Name,
            Prefix = k.Prefix,
            CreatedAt = k.CreatedAt,
            LastUsedAt = k.LastUsedAt,
            IsRevoked = k.RevokedAt != null
        }).ToList();
    }

    /// <summary>
    /// Revoke one of my API keys
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RevokeKey(int id)
    {
        // only finds keys that belong to me
        var apiKey = await _apiKeyRepository.GetForUserByIdAsync(GetUserId(), id);

        if (apiKey == null)
        {
            return NotFound(ErrorDto.Create(StatusCodes.Status404NotFound, $"You don't have a key with the id {id}."));
        }

        // revoking twice is fine, it just stays revoked
        apiKey.RevokedAt ??= DateTime.UtcNow;
        await _apiKeyRepository.SaveChangesAsync();

        return NoContent();
    }

    private int GetUserId()
    {
        return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }
}
