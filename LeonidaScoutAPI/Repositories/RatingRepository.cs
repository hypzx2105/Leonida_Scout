using LeonidaScoutAPI.Data;
using LeonidaScoutAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace LeonidaScoutAPI.Repositories;

public class RatingRepository : IRatingRepository
{
    private readonly LeonidaScoutContext _context;

    public RatingRepository(LeonidaScoutContext context)
    {
        _context = context;
    }

    // rating again replaces the old stars instead of adding a new rating
    public async Task SaveAsync(int discoveryId, int userId, int stars)
    {
        var rating = await _context.Ratings
            .FirstOrDefaultAsync(r => r.DiscoveryId == discoveryId && r.UserId == userId);

        if (rating == null)
        {
            _context.Ratings.Add(new Rating
            {
                DiscoveryId = discoveryId,
                UserId = userId,
                Stars = stars
            });
        }
        else
        {
            rating.Stars = stars;
        }

        await _context.SaveChangesAsync();
    }
}
