using LeonidaScoutAPI.DTOs;
using LeonidaScoutAPI.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace LeonidaScoutAPI.Controllers;

[Route("api/v1/regions")]
[ApiController]
public class RegionsController : ControllerBase
{
    private readonly IRegionRepository _regionRepository;

    public RegionsController(IRegionRepository regionRepository)
    {
        _regionRepository = regionRepository;
    }

    /// <summary>
    /// Gets the 6 regions of Leonida and how many places each one has.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<RegionDto>>> GetRegions()
    {
        return await _regionRepository.GetAllAsync();
    }

    /// <summary>
    /// Gets one region by its slug, e.g. vice-city.
    /// </summary>
    [HttpGet("{slug}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RegionDto>> GetRegion(string slug)
    {
        var region = await _regionRepository.GetBySlugAsync(slug);

        if (region == null)
        {
            return NotFound();
        }

        return region;
    }
}
