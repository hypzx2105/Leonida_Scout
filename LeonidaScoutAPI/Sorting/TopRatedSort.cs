using LeonidaScoutAPI.Models;

namespace LeonidaScoutAPI.Sorting;

public class TopRatedSort : IDiscoverySort
{
    // highest average first, posts with no ratings go last
    public IQueryable<Discovery> Apply(IQueryable<Discovery> discoveries)
    {
        return discoveries
            .OrderByDescending(d => d.Ratings.Average(r => (double?)r.Stars) ?? 0)
            .ThenByDescending(d => d.Ratings.Count)
            .ThenByDescending(d => d.Id);
    }
}
