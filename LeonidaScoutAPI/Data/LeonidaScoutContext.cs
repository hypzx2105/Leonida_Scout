using LeonidaScoutAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace LeonidaScoutAPI.Data;

public class LeonidaScoutContext : DbContext
{
    public LeonidaScoutContext(DbContextOptions<LeonidaScoutContext> options) : base(options)
    {
    }

    public DbSet<Region> Regions { get; set; } = null!;
    public DbSet<Place> Places { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // store the category as text instead of a number
        modelBuilder.Entity<Place>()
            .Property(p => p.Category)
            .HasConversion<string>();
    }
}
