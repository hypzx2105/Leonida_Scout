using LeonidaScoutAPI.DTOs;
using LeonidaScoutAPI.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeonidaScoutAPI.Controllers;

[Route("api/v1/regions")]
[ApiController]
[Authorize(Policy = "MapAccess")]
[ProducesResponseType(typeof(ErrorDto), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ErrorDto), StatusCodes.Status429TooManyRequests)]
public class RegionsController : ControllerBase
{
    private readonly IRegionRepository _regionRepository;

    public RegionsController(IRegionRepository regionRepository)
    {
        _regionRepository = regionRepository;
    }

    /// <summary>
    /// Get all regions
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<RegionDto>>> GetRegions()
    {
        return await _regionRepository.GetAllAsync();
    }

    /// <summary>
    /// Get a region by slug
    /// </summary>
    [HttpGet("{slug}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RegionDto>> GetRegion(string slug)
    {
        var region = await _regionRepository.GetBySlugAsync(slug);

        if (region == null)
        {
            return NotFound(ErrorDto.Create(StatusCodes.Status404NotFound, $"No region with the slug '{slug}'."));
        }

        return region;
    }
}
