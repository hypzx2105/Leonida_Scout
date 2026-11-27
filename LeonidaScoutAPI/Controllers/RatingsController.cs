using System.Security.Claims;
using LeonidaScoutAPI.DTOs;
using LeonidaScoutAPI.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeonidaScoutAPI.Controllers;

[Route("api/v1/discoveries/{id:int}/rating")]
[ApiController]
[Authorize]
public class RatingsController : ControllerBase
{
    private readonly IDiscoveryRepository _discoveryRepository;
    private readonly IRatingRepository _ratingRepository;

    public RatingsController(IDiscoveryRepository discoveryRepository, IRatingRepository ratingRepository)
    {
        _discoveryRepository = discoveryRepository;
        _ratingRepository = ratingRepository;
    }

    /// <summary>
    /// Rate a discovery
    /// </summary>
    [HttpPut]
    public async Task<ActionResult<DiscoveryDto>> RateDiscovery(int id, CreateRatingDto dto)
    {
        var discovery = await _discoveryRepository.GetByIdAsync(id);

        if (discovery == null)
        {
            return NotFound(ErrorDto.Create(StatusCodes.Status404NotFound, $"No discovery with the id {id}."));
        }

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        if (discovery.AuthorId == userId)
        {
            return StatusCode(StatusCodes.Status403Forbidden,
                ErrorDto.Create(StatusCodes.Status403Forbidden, "You can't rate your own discovery."));
        }

        await _ratingRepository.SaveAsync(id, userId, dto.Stars.GetValueOrDefault());

        // send back the discovery so the new average shows straight away
        return Ok(await _discoveryRepository.GetDtoByIdAsync(id));
    }
}
