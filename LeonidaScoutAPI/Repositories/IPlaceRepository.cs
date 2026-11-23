using LeonidaScoutAPI.DTOs;

namespace LeonidaScoutAPI.Repositories;

public interface IPlaceRepository
{
    Task<PagedResultDto<PlaceDto>> GetPlacesAsync(PlaceQueryDto query);
    Task<PlaceDto?> GetByIdAsync(int id);
}
