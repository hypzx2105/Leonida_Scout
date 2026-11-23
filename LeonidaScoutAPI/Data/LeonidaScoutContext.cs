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
        // saves the category as text ("Business") instead of a number so the table is easier to read
        modelBuilder.Entity<Place>()
            .Property(p => p.Category)
            .HasConversion<string>();
    }
}
