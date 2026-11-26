using LeonidaScoutAPI.Models;

namespace LeonidaScoutAPI.Sorting;

// strategy pattern, each way of sorting the feed is its own class
public interface IDiscoverySort
{
    IQueryable<Discovery> Apply(IQueryable<Discovery> discoveries);
}
