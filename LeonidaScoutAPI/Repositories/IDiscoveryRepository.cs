using LeonidaScoutAPI.DTOs;
using LeonidaScoutAPI.Models;
using LeonidaScoutAPI.Sorting;

namespace LeonidaScoutAPI.Repositories;

public interface IDiscoveryRepository
{
    Task<PagedResultDto<DiscoveryDto>> GetDiscoveriesAsync(DiscoveryQueryDto query, IDiscoverySort sort);
    Task<DiscoveryDto?> GetDtoByIdAsync(int id);
    Task<List<DiscoveryDto>> GetNotDoneAsync(int userId, string regionSlug);
    Task<Discovery?> GetByIdAsync(int id);
    Task AddAsync(Discovery discovery);
    Task UpdateAsync(Discovery discovery);
    Task DeleteAsync(Discovery discovery);
}
