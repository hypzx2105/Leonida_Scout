using System.Linq.Expressions;
using LeonidaScoutAPI.Data;
using LeonidaScoutAPI.DTOs;
using LeonidaScoutAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace LeonidaScoutAPI.Repositories;

public class PlaceRepository : IPlaceRepository
{
    private readonly LeonidaScoutContext _context;

    private static readonly Expression<Func<Place, PlaceDto>> ToDto = p => new PlaceDto
    {
        Id = p.Id,
        Name = p.Name,
        Area = p.Area,
        Category = p.Category,
        X = p.X,
        Y = p.Y,
        RegionSlug = p.Region!.Slug,
        RegionName = p.Region!.Name
    };

    public PlaceRepository(LeonidaScoutContext context)
    {
        _context = context;
    }

    public async Task<PagedResultDto<PlaceDto>> GetPlacesAsync(PlaceQueryDto query)
    {
        var places = _context.Places.AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Region))
        {
            var region = query.Region.ToLower();
            places = places.Where(p => p.Region!.Slug == region);
        }

        if (query.Category != null)
        {
            var category = query.Category.Value;
            places = places.Where(p => p.Category == category);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            // LIKE in SQLite ignores upper/lower case
            places = places.Where(p => EF.Functions.Like(p.Name, "%" + query.Search + "%"));
        }

        // total before paging, so the client knows how many pages there are
        var total = await places.CountAsync();

        var items = await places
            .OrderBy(p => p.Name)
            .ThenBy(p => p.Id)
            .Skip(query.Offset)
            .Take(query.Limit)
            .Select(ToDto)
            .ToListAsync();

        return new PagedResultDto<PlaceDto>
        {
            Total = total,
            Limit = query.Limit,
            Offset = query.Offset,
            Items = items
        };
    }

    public async Task<PlaceDto?> GetByIdAsync(int id)
    {
        return await _context.Places
            .Where(p => p.Id == id)
            .Select(ToDto)
            .FirstOrDefaultAsync();
    }
}
