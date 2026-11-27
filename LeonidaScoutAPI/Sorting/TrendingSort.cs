using LeonidaScoutAPI.Models;

namespace LeonidaScoutAPI.Sorting;

public class TrendingSort : IDiscoverySort
{
    // most ratings in the last 7 days, then the newest
    public IQueryable<Discovery> Apply(IQueryable<Discovery> discoveries)
    {
        var weekAgo = DateTime.UtcNow.AddDays(-7);

        return discoveries
            .OrderByDescending(d => d.Ratings.Count(r => r.CreatedAt >= weekAgo))
            .ThenByDescending(d => d.CreatedAt)
            .ThenByDescending(d => d.Id);
    }
}
