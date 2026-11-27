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
    public DbSet<User> Users { get; set; } = null!;
    public DbSet<ApiKey> ApiKeys { get; set; } = null!;
    public DbSet<Discovery> Discoveries { get; set; } = null!;
    public DbSet<Rating> Ratings { get; set; } = null!;
    public DbSet<Completion> Completions { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // enums saved as text
        modelBuilder.Entity<Place>()
            .Property(p => p.Category)
            .HasConversion<string>();

        modelBuilder.Entity<User>()
            .Property(u => u.Role)
            .HasConversion<string>();

        modelBuilder.Entity<Discovery>()
            .Property(d => d.Type)
            .HasConversion<string>();

        // email and username must be unique
        modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
        modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();

        // keys are looked up by their hash on every request
        modelBuilder.Entity<ApiKey>().HasIndex(k => k.KeyHash).IsUnique();

        // one rating and one completion for each player on each discovery
        modelBuilder.Entity<Rating>().HasIndex(r => new { r.DiscoveryId, r.UserId }).IsUnique();
        modelBuilder.Entity<Completion>().HasIndex(c => new { c.DiscoveryId, c.UserId }).IsUnique();
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
    }
}
