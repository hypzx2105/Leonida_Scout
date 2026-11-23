using LeonidaScoutAPI.DTOs;
using LeonidaScoutAPI.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace LeonidaScoutAPI.Controllers;

[Route("api/v1/places")]
[ApiController]
public class PlacesController : ControllerBase
{
    private readonly IPlaceRepository _placeRepository;

    public PlacesController(IPlaceRepository placeRepository)
    {
        _placeRepository = placeRepository;
    }

    /// <summary>
    /// Gets the places on the map. Can filter by region, category or name, and uses limit/offset paging.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResultDto<PlaceDto>>> GetPlaces([FromQuery] PlaceQueryDto query)
    {
        return await _placeRepository.GetPlacesAsync(query);
    }

    /// <summary>
    /// Gets one place by its id.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PlaceDto>> GetPlace(int id)
    {
        var place = await _placeRepository.GetByIdAsync(id);

        if (place == null)
        {
            return NotFound();
        }

        return place;
    }
}
