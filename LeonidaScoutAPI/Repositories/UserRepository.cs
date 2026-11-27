using LeonidaScoutAPI.Data;
using LeonidaScoutAPI.DTOs;
using LeonidaScoutAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace LeonidaScoutAPI.Repositories;

public class UserRepository : IUserRepository
{
    private readonly LeonidaScoutContext _context;

    public UserRepository(LeonidaScoutContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        return await _context.Users.FindAsync(id);
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        var lowerEmail = email.ToLower();
        return await _context.Users.FirstOrDefaultAsync(u => u.Email == lowerEmail);
    }

    public async Task<User?> GetByUsernameAsync(string username)
    {
        var lowerUsername = username.ToLower();
        return await _context.Users.FirstOrDefaultAsync(u => u.Username.ToLower() == lowerUsername);
    }

    // counts are done in the db, wanted level and badge are added in the controller
    public async Task<ProfileDto?> GetProfileAsync(string username)
    {
        var lowerUsername = username.ToLower();

        return await _context.Users
            .Where(u => u.Username.ToLower() == lowerUsername)
            .Select(u => new ProfileDto
            {
                Username = u.Username,
                Role = u.Role,
                JoinedAt = u.CreatedAt,
                PostCount = u.Discoveries.Count,
                StarsReceived = u.Discoveries.SelectMany(d => d.Ratings).Sum(r => r.Stars)
            })
            .FirstOrDefaultAsync();
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        var lowerEmail = email.ToLower();
        return await _context.Users.AnyAsync(u => u.Email == lowerEmail);
    }

    public async Task<bool> UsernameExistsAsync(string username)
    {
        var lowerUsername = username.ToLower();
        return await _context.Users.AnyAsync(u => u.Username.ToLower() == lowerUsername);
    }

    public async Task AddAsync(User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
    }
}
