using LeonidaScoutAPI.DTOs;

namespace LeonidaScoutAPI.Repositories;

public interface IProgressRepository
{
    Task MarkDoneAsync(int discoveryId, int userId);
    Task UndoAsync(int discoveryId, int userId);
    Task<List<RegionProgressDto>> GetProgressAsync(int userId);
}
