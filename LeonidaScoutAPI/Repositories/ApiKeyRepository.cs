using LeonidaScoutAPI.Data;
using LeonidaScoutAPI.Models;
using LeonidaScoutAPI.Services;
using Microsoft.EntityFrameworkCore;

namespace LeonidaScoutAPI.Repositories;

public class ApiKeyRepository : IApiKeyRepository
{
    private readonly LeonidaScoutContext _context;

    public ApiKeyRepository(LeonidaScoutContext context)
    {
        _context = context;
    }

    public async Task<List<ApiKey>> GetForUserAsync(int userId)
    {
        return await _context.ApiKeys
            .Where(k => k.UserId == userId)
            .OrderByDescending(k => k.CreatedAt)
            .ToListAsync();
    }

    public async Task<ApiKey?> GetForUserByIdAsync(int userId, int id)
    {
        return await _context.ApiKeys.FirstOrDefaultAsync(k => k.Id == id && k.UserId == userId);
    }

    public async Task<int> CountActiveAsync(int userId)
    {
        return await _context.ApiKeys.CountAsync(k => k.UserId == userId && k.RevokedAt == null);
    }

    public async Task<ApiKey?> FindActiveAsync(string key)
    {
        // hash what was sent and compare with the saved hashes
        var hash = ApiKeyGenerator.Hash(key);

        return await _context.ApiKeys
            .Include(k => k.User)
            .FirstOrDefaultAsync(k => k.KeyHash == hash && k.RevokedAt == null);
    }

    public async Task AddAsync(ApiKey apiKey)
    {
        _context.ApiKeys.Add(apiKey);
        await _context.SaveChangesAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
