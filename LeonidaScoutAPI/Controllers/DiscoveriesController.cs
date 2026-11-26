using System.Security.Claims;
using LeonidaScoutAPI.DTOs;
using LeonidaScoutAPI.Models;
using LeonidaScoutAPI.Repositories;
using LeonidaScoutAPI.Services;
using LeonidaScoutAPI.Sorting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeonidaScoutAPI.Controllers;

[Route("api/v1/discoveries")]
[ApiController]
public class DiscoveriesController : ControllerBase
{
    private const long MaxPhotoBytes = 5 * 1024 * 1024;
    private static readonly List<string> PhotoTypes = new List<string> { "image/jpeg", "image/png", "image/webp" };

    private readonly IDiscoveryRepository _discoveryRepository;
    private readonly IPhotoStorage _photoStorage;

    public DiscoveriesController(IDiscoveryRepository discoveryRepository, IPhotoStorage photoStorage)
    {
        _discoveryRepository = discoveryRepository;
        _photoStorage = photoStorage;
    }

    /// <summary>
    /// Get the community feed
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PagedResultDto<DiscoveryDto>>> GetDiscoveries([FromQuery] DiscoveryQueryDto query)
    {
        var sort = DiscoverySorts.Get(query.Sort);

        if (sort == null)
        {
            var error = ErrorDto.Create(StatusCodes.Status400BadRequest, "Unknown sort option.");
            error.Details.Add(new ErrorDetailDto
            {
                Field = "sort",
                Issue = "Use one of: " + string.Join(", ", DiscoverySorts.Options)
            });
            return BadRequest(error);
        }

        return await _discoveryRepository.GetDiscoveriesAsync(query, sort);
    }

    /// <summary>
    /// Get a discovery by id
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<DiscoveryDto>> GetDiscovery(int id)
    {
        var discovery = await _discoveryRepository.GetDtoByIdAsync(id);

        if (discovery == null)
        {
            return NotFound(ErrorDto.Create(StatusCodes.Status404NotFound, $"No discovery with the id {id}."));
        }

        return discovery;
    }

    /// <summary>
    /// Post a discovery
    /// </summary>
    [HttpPost]
    [Authorize]
    public async Task<ActionResult<DiscoveryDto>> CreateDiscovery(CreateDiscoveryDto dto)
    {
        var discovery = new Discovery
        {
            Title = dto.Title.Trim(),
            Description = dto.Description.Trim(),
            Type = dto.Type.GetValueOrDefault(),
            X = dto.X.GetValueOrDefault(),
            Y = dto.Y.GetValueOrDefault(),
            VideoUrl = string.IsNullOrWhiteSpace(dto.VideoUrl) ? null : dto.VideoUrl.Trim(),
            AuthorId = GetUserId()
        };

        await _discoveryRepository.AddAsync(discovery);

        var created = await _discoveryRepository.GetDtoByIdAsync(discovery.Id);
        return CreatedAtAction(nameof(GetDiscovery), new { id = discovery.Id }, created);
    }

    /// <summary>
    /// Edit my discovery
    /// </summary>
    [HttpPut("{id:int}")]
    [Authorize]
    public async Task<IActionResult> UpdateDiscovery(int id, UpdateDiscoveryDto dto)
    {
        var discovery = await _discoveryRepository.GetByIdAsync(id);

        if (discovery == null)
        {
            return NotFound(ErrorDto.Create(StatusCodes.Status404NotFound, $"No discovery with the id {id}."));
        }

        // admins can delete posts but not edit them
        if (discovery.AuthorId != GetUserId())
        {
            return StatusCode(StatusCodes.Status403Forbidden,
                ErrorDto.Create(StatusCodes.Status403Forbidden, "Only the author can edit this discovery."));
        }

        discovery.Title = dto.Title.Trim();
        discovery.Description = dto.Description.Trim();
        discovery.Type = dto.Type.GetValueOrDefault();
        discovery.X = dto.X.GetValueOrDefault();
        discovery.Y = dto.Y.GetValueOrDefault();
        discovery.VideoUrl = string.IsNullOrWhiteSpace(dto.VideoUrl) ? null : dto.VideoUrl.Trim();
        discovery.UpdatedAt = DateTime.UtcNow;

        await _discoveryRepository.UpdateAsync(discovery);

        return NoContent();
    }

    /// <summary>
    /// Delete a discovery
    /// </summary>
    [HttpDelete("{id:int}")]
    [Authorize]
    public async Task<IActionResult> DeleteDiscovery(int id)
    {
        var discovery = await _discoveryRepository.GetByIdAsync(id);

        if (discovery == null)
        {
            return NotFound(ErrorDto.Create(StatusCodes.Status404NotFound, $"No discovery with the id {id}."));
        }

        if (discovery.AuthorId != GetUserId() && !User.IsInRole("Admin"))
        {
            return StatusCode(StatusCodes.Status403Forbidden,
                ErrorDto.Create(StatusCodes.Status403Forbidden, "Only the author or an admin can delete this discovery."));
        }

        if (discovery.PhotoUrl != null)
        {
            await _photoStorage.DeleteAsync(discovery.PhotoUrl);
        }

        await _discoveryRepository.DeleteAsync(discovery);

        return NoContent();
    }

    /// <summary>
    /// Upload or replace the photo of my discovery
    /// </summary>
    [HttpPost("{id:int}/photo")]
    [Authorize]
    public async Task<ActionResult<DiscoveryDto>> UploadPhoto(int id, IFormFile photo)
    {
        var discovery = await _discoveryRepository.GetByIdAsync(id);

        if (discovery == null)
        {
            return NotFound(ErrorDto.Create(StatusCodes.Status404NotFound, $"No discovery with the id {id}."));
        }

        if (discovery.AuthorId != GetUserId())
        {
            return StatusCode(StatusCodes.Status403Forbidden,
                ErrorDto.Create(StatusCodes.Status403Forbidden, "Only the author can change the photo."));
        }

        if (photo.Length == 0 || photo.Length > MaxPhotoBytes || !PhotoTypes.Contains(photo.ContentType))
        {
            var error = ErrorDto.Create(StatusCodes.Status400BadRequest, "The photo isn't valid.");
            error.Details.Add(new ErrorDetailDto { Field = "photo", Issue = "Has to be a jpg, png or webp under 5MB." });
            return BadRequest(error);
        }

        // replacing the photo, so delete the old one
        if (discovery.PhotoUrl != null)
        {
            await _photoStorage.DeleteAsync(discovery.PhotoUrl);
        }

        var extension = ".jpg";

        if (photo.ContentType == "image/png")
        {
            extension = ".png";
        }
        else if (photo.ContentType == "image/webp")
        {
            extension = ".webp";
        }

        // random part in the name so two uploads never clash
        discovery.PhotoUrl = await _photoStorage.SaveAsync(photo, discovery.Id + "-" + Guid.NewGuid().ToString("N") + extension);
        discovery.UpdatedAt = DateTime.UtcNow;

        await _discoveryRepository.UpdateAsync(discovery);

        return Ok(await _discoveryRepository.GetDtoByIdAsync(id));
    }

    private int GetUserId()
    {
        return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }
}
