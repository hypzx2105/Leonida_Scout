using System.Linq.Expressions;
using LeonidaScoutAPI.Data;
using LeonidaScoutAPI.DTOs;
using LeonidaScoutAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace LeonidaScoutAPI.Repositories;

public class RegionRepository : IRegionRepository
{
    private readonly LeonidaScoutContext _context;

    // used in Select so EF turns it into SQL and the database does the count
    private static readonly Expression<Func<Region, RegionDto>> ToDto = r => new RegionDto
    {
        Id = r.Id,
        Name = r.Name,
        Slug = r.Slug,
        Description = r.Description,
        Colour = r.Colour,
        CentreX = r.CentreX,
        CentreY = r.CentreY,
        PlaceCount = r.Places.Count
    };

    public RegionRepository(LeonidaScoutContext context)
    {
        _context = context;
    }

    public async Task<List<RegionDto>> GetAllAsync()
    {
        return await _context.Regions
            .OrderBy(r => r.Id)
            .Select(ToDto)
            .ToListAsync();
    }

    public async Task<RegionDto?> GetBySlugAsync(string slug)
    {
        var lowerSlug = slug.ToLower();

        return await _context.Regions
            .Where(r => r.Slug == lowerSlug)
            .Select(ToDto)
            .FirstOrDefaultAsync();
    }
}
