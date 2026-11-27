using System.Security.Claims;
using LeonidaScoutAPI.DTOs;
using LeonidaScoutAPI.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeonidaScoutAPI.Controllers;

[Route("api/v1/users/me/progress")]
[ApiController]
[Authorize]
public class ProgressController : ControllerBase
{
    private readonly IProgressRepository _progressRepository;
    private readonly IRegionRepository _regionRepository;
    private readonly IDiscoveryRepository _discoveryRepository;

    public ProgressController(IProgressRepository progressRepository, IRegionRepository regionRepository,
        IDiscoveryRepository discoveryRepository)
    {
        _progressRepository = progressRepository;
        _regionRepository = regionRepository;
        _discoveryRepository = discoveryRepository;
    }

    /// <summary>
    /// Get my progress in each region
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<RegionProgressDto>>> GetProgress()
    {
        return await _progressRepository.GetProgressAsync(GetUserId());
    }

    /// <summary>
    /// Get the discoveries I haven't done in a region
    /// </summary>
    [HttpGet("{regionSlug}")]
    public async Task<ActionResult<List<DiscoveryDto>>> GetNotDone(string regionSlug)
    {
        var region = await _regionRepository.GetBySlugAsync(regionSlug);

        if (region == null)
        {
            return NotFound(ErrorDto.Create(StatusCodes.Status404NotFound, $"No region with the slug '{regionSlug}'."));
        }

        return await _discoveryRepository.GetNotDoneAsync(GetUserId(), region.Slug);
    }

    private int GetUserId()
    {
        return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }
}
