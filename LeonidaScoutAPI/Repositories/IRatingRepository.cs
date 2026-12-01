namespace LeonidaScoutAPI.Repositories;

public interface IRatingRepository
{
    Task SaveAsync(int discoveryId, int userId, int stars);
}
