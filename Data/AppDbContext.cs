using Microsoft.EntityFrameworkCore;
using PakistanTourPlanner.Models;

namespace PakistanTourPlanner.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Location> Locations { get; set; }
    public DbSet<LocationImage> LocationImages { get; set; }
    public DbSet<MonthlyWeather> MonthlyWeathers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LocationImage>()
            .HasOne(i => i.Location)
            .WithMany(l => l.Images)
            .HasForeignKey(i => i.LocationId);

        modelBuilder.Entity<MonthlyWeather>()
            .HasOne(m => m.Location)
            .WithMany(l => l.MonthlyWeathers)
            .HasForeignKey(m => m.LocationId);
    }
}
