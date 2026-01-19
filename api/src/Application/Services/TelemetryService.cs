using Application.DTO;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public class TelemetryService : ITelemetryService, IDisposable
{
    private readonly ITelemetryRepository _repository;
    public TelemetryService(
        ITelemetryRepository repository
    )
    {
        _repository = repository;
    }
    public Task ProcessAsync(TelemetryDto telemetry)
    {
        // Aqui futuramente:
        // - Validar dados
        // - Persistir no banco
        // - Disparar alertas
        var entity = new Telemetry
        {
            device_id = telemetry.DeviceId,
            humidity = telemetry.Humidity,
            temperature = telemetry.Temperature,
            timestamp = telemetry.Timestamp
        };

        _repository.AddAsync(entity);
        Console.WriteLine($"Telemetry from {telemetry.DeviceId}");
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
    }

}
