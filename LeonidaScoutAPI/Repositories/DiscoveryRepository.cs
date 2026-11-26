using System.Linq.Expressions;
using LeonidaScoutAPI.Data;
using LeonidaScoutAPI.DTOs;
using LeonidaScoutAPI.Models;
using LeonidaScoutAPI.Services;
using LeonidaScoutAPI.Sorting;
using Microsoft.EntityFrameworkCore;

namespace LeonidaScoutAPI.Repositories;

public class DiscoveryRepository : IDiscoveryRepository
{
    private readonly LeonidaScoutContext _context;

    private static readonly Expression<Func<Discovery, DiscoveryDto>> ToDto = d => new DiscoveryDto
    {
        Id = d.Id,
        Title = d.Title,
        Description = d.Description,
        Type = d.Type,
        X = d.X,
        Y = d.Y,
        RegionSlug = d.Region!.Slug,
        RegionName = d.Region!.Name,
        PhotoUrl = d.PhotoUrl,
        VideoUrl = d.VideoUrl,
        Author = d.Author!.Username,
        CreatedAt = d.CreatedAt,
        UpdatedAt = d.UpdatedAt
    };

    public DiscoveryRepository(LeonidaScoutContext context)
    {
        _context = context;
    }

    public async Task<PagedResultDto<DiscoveryDto>> GetDiscoveriesAsync(DiscoveryQueryDto query, IDiscoverySort sort)
    {
        var discoveries = _context.Discoveries.AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Region))
        {
            var region = query.Region.ToLower();
            discoveries = discoveries.Where(d => d.Region!.Slug == region);
        }

        if (query.Type != null)
        {
            var type = query.Type.Value;
            discoveries = discoveries.Where(d => d.Type == type);
        }

        if (!string.IsNullOrWhiteSpace(query.Author))
        {
            var author = query.Author.ToLower();
            discoveries = discoveries.Where(d => d.Author!.Username.ToLower() == author);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            discoveries = discoveries.Where(d => EF.Functions.Like(d.Title, "%" + query.Search + "%"));
        }

        var total = await discoveries.CountAsync();

        var items = await sort.Apply(discoveries)
            .Skip(query.Offset)
            .Take(query.Limit)
            .Select(ToDto)
            .ToListAsync();

        return new PagedResultDto<DiscoveryDto>
        {
            Total = total,
            Limit = query.Limit,
            Offset = query.Offset,
            Items = items
        };
    }

    public async Task<DiscoveryDto?> GetDtoByIdAsync(int id)
    {
        return await _context.Discoveries
            .Where(d => d.Id == id)
            .Select(ToDto)
            .FirstOrDefaultAsync();
    }

    public async Task<Discovery?> GetByIdAsync(int id)
    {
        return await _context.Discoveries.FindAsync(id);
    }

    public async Task AddAsync(Discovery discovery)
    {
        discovery.RegionId = await FindRegionIdAsync(discovery.X, discovery.Y);
        _context.Discoveries.Add(discovery);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Discovery discovery)
    {
        // the position can change, so the region can too
        discovery.RegionId = await FindRegionIdAsync(discovery.X, discovery.Y);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Discovery discovery)
    {
        _context.Discoveries.Remove(discovery);
        await _context.SaveChangesAsync();
    }

    // same rule as the seeded places, closest region centre
    private async Task<int> FindRegionIdAsync(double x, double y)
    {
        var regions = await _context.Regions.ToListAsync();
        return RegionFinder.FindClosest(regions, x, y).Id;
    }
}
