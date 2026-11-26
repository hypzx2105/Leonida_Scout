using LeonidaScoutAPI.DTOs;
using LeonidaScoutAPI.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeonidaScoutAPI.Controllers;

[Route("api/v1/regions")]
[ApiController]
[Authorize(Policy = "MapAccess")]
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
    public async Task<ActionResult<List<RegionDto>>> GetRegions()
    {
        return await _regionRepository.GetAllAsync();
    }

    /// <summary>
    /// Get a region by slug
    /// </summary>
    [HttpGet("{slug}")]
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
