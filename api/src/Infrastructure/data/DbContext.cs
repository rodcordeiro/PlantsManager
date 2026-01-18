using Microsoft.EntityFrameworkCore;
using Domain.Entities;
public class PlantManagerDbContext : DbContext
{
    public PlantManagerDbContext(DbContextOptions<PlantManagerDbContext> options)
    : base(options) { }


    public DbSet<Plant> Plants => Set<Plant>();
    public DbSet<Device> Devices => Set<Device>();
    public DbSet<Telemetry> Telemetries => Set<Telemetry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PlantManagerDbContext).Assembly);
    }
}