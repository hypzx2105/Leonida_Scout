using LeonidaScoutAPI.Models;

namespace LeonidaScoutAPI.Sorting;

public class OldestFirstSort : IDiscoverySort
{
    public IQueryable<Discovery> Apply(IQueryable<Discovery> discoveries)
    {
        return discoveries.OrderBy(d => d.CreatedAt).ThenBy(d => d.Id);
    }
}
