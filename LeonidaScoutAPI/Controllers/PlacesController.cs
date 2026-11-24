using LeonidaScoutAPI.DTOs;
using LeonidaScoutAPI.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeonidaScoutAPI.Controllers;

[Route("api/v1/places")]
[ApiController]
[Authorize(Policy = "MapAccess")]
[ProducesResponseType(typeof(ErrorDto), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ErrorDto), StatusCodes.Status429TooManyRequests)]
public class PlacesController : ControllerBase
{
    private readonly IPlaceRepository _placeRepository;

    public PlacesController(IPlaceRepository placeRepository)
    {
        _placeRepository = placeRepository;
    }

    /// <summary>
    /// Get places, with filters and paging
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResultDto<PlaceDto>>> GetPlaces([FromQuery] PlaceQueryDto query)
    {
        return await _placeRepository.GetPlacesAsync(query);
    }

    /// <summary>
    /// Get a place by id
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PlaceDto>> GetPlace(int id)
    {
        var place = await _placeRepository.GetByIdAsync(id);

        if (place == null)
        {
            return NotFound(ErrorDto.Create(StatusCodes.Status404NotFound, $"No place with the id {id}."));
        }

        return place;
    }
}
