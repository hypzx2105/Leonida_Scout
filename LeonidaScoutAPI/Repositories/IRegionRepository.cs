using LeonidaScoutAPI.DTOs;

namespace LeonidaScoutAPI.Repositories;

public interface IRegionRepository
{
    Task<List<RegionDto>> GetAllAsync();
    Task<RegionDto?> GetBySlugAsync(string slug);
}
