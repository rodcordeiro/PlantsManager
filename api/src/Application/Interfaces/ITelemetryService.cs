using Application.DTO;

namespace Application.Interfaces;

public interface ITelemetryService
{
    Task ProcessAsync(TelemetryDto telemetry);
}
