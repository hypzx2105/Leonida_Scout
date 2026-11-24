using LeonidaScoutAPI.Models;

namespace LeonidaScoutAPI.Repositories;

public interface IApiKeyRepository
{
    Task<List<ApiKey>> GetForUserAsync(int userId);
    Task<ApiKey?> GetForUserByIdAsync(int userId, int id);
    Task<int> CountActiveAsync(int userId);
    Task<ApiKey?> FindActiveAsync(string key);
    Task AddAsync(ApiKey apiKey);
    Task SaveChangesAsync();
}
