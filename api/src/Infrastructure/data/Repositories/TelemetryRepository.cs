using Domain.Entities;
using Domain.Interfaces;

namespace Infrastructure.Repositories;

public class TelemetryRepository(PlantManagerDbContext context) : ITelemetryRepository
{
    private readonly PlantManagerDbContext _context = context;

    public async Task AddAsync(Telemetry entity)
    {
        await _context.Telemetries.AddAsync(entity);
        await _context.SaveChangesAsync();
    }
    
}
