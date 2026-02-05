using Microsoft.EntityFrameworkCore;

namespace HANGFIREDEMO;

internal sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }

    public DbSet<WeatherForecast> WeatherForecasts { get; set; }
}
