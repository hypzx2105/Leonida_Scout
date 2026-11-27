using System.Security.Claims;
using LeonidaScoutAPI.DTOs;
using LeonidaScoutAPI.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeonidaScoutAPI.Controllers;

[Route("api/v1/discoveries/{id:int}/completion")]
[ApiController]
[Authorize]
public class CompletionsController : ControllerBase
{
    private readonly IDiscoveryRepository _discoveryRepository;
    private readonly IProgressRepository _progressRepository;

    public CompletionsController(IDiscoveryRepository discoveryRepository, IProgressRepository progressRepository)
    {
        _discoveryRepository = discoveryRepository;
        _progressRepository = progressRepository;
    }

    /// <summary>
    /// Mark a discovery as done
    /// </summary>
    [HttpPut]
    public async Task<IActionResult> MarkDone(int id)
    {
        var discovery = await _discoveryRepository.GetByIdAsync(id);

        if (discovery == null)
        {
            return NotFound(ErrorDto.Create(StatusCodes.Status404NotFound, $"No discovery with the id {id}."));
        }

        await _progressRepository.MarkDoneAsync(id, GetUserId());

        return NoContent();
    }

    /// <summary>
    /// Undo a discovery I marked as done
    /// </summary>
    [HttpDelete]
    public async Task<IActionResult> Undo(int id)
    {
        var discovery = await _discoveryRepository.GetByIdAsync(id);

        if (discovery == null)
        {
            return NotFound(ErrorDto.Create(StatusCodes.Status404NotFound, $"No discovery with the id {id}."));
        }

        await _progressRepository.UndoAsync(id, GetUserId());

        return NoContent();
    }

    private int GetUserId()
    {
        return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }
}
