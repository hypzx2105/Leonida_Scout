using LeonidaScoutAPI.Models;

namespace LeonidaScoutAPI.Sorting;

public class NewestFirstSort : IDiscoverySort
{
    public IQueryable<Discovery> Apply(IQueryable<Discovery> discoveries)
    {
        return discoveries.OrderByDescending(d => d.CreatedAt).ThenByDescending(d => d.Id);
    }
}
