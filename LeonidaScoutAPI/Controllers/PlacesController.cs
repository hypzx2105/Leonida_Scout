using LeonidaScoutAPI.DTOs;
using LeonidaScoutAPI.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeonidaScoutAPI.Controllers;

[Route("api/v1/places")]
[ApiController]
[Authorize(Policy = "MapAccess")]
public class PlacesController : ControllerBase
{
    private readonly IPlaceRepository _placeRepository;

    public PlacesController(IPlaceRepository placeRepository)
    {
        _placeRepository = placeRepository;
    }

    /// <summary>
    /// Get places
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PagedResultDto<PlaceDto>>> GetPlaces([FromQuery] PlaceQueryDto query)
    {
        return await _placeRepository.GetPlacesAsync(query);
    }

    /// <summary>
    /// Get a place by id
    /// </summary>
    [HttpGet("{id:int}")]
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
