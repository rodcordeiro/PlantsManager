using Domain.Entities;

namespace Domain.Interfaces;

public interface ITelemetryRepository
{
    Task AddAsync(Telemetry entity);
}