using LeonidaScoutAPI.Data;
using LeonidaScoutAPI.DTOs;
using LeonidaScoutAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace LeonidaScoutAPI.Repositories;

public class ProgressRepository : IProgressRepository
{
    private readonly LeonidaScoutContext _context;

    public ProgressRepository(LeonidaScoutContext context)
    {
        _context = context;
    }

    public async Task MarkDoneAsync(int discoveryId, int userId)
    {
        var alreadyDone = await _context.Completions
            .AnyAsync(c => c.DiscoveryId == discoveryId && c.UserId == userId);

        // marking it twice is fine, it just stays done
        if (!alreadyDone)
        {
            _context.Completions.Add(new Completion
            {
                DiscoveryId = discoveryId,
                UserId = userId
            });
            await _context.SaveChangesAsync();
        }
    }

    public async Task UndoAsync(int discoveryId, int userId)
    {
        var completion = await _context.Completions
            .FirstOrDefaultAsync(c => c.DiscoveryId == discoveryId && c.UserId == userId);

        if (completion != null)
        {
            _context.Completions.Remove(completion);
            await _context.SaveChangesAsync();
        }
    }

    // the total counts every discovery in the region, so a new post makes it go up for everyone
    public async Task<List<RegionProgressDto>> GetProgressAsync(int userId)
    {
        return await _context.Regions
            .OrderBy(r => r.Id)
            .Select(r => new RegionProgressDto
            {
                RegionSlug = r.Slug,
                RegionName = r.Name,
                Done = r.Discoveries.Count(d => d.Completions.Any(c => c.UserId == userId)),
                Total = r.Discoveries.Count
            })
            .ToListAsync();
    }
}
