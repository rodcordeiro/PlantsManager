using Application.DTO;
using Application.Interfaces;

namespace Application.Services;

public class TelemetryService : ITelemetryService, IDisposable
{

    public Task ProcessAsync(TelemetryDto telemetry)
    {
        // Aqui futuramente:
        // - Validar dados
        // - Persistir no banco
        // - Disparar alertas


        Console.WriteLine($"Telemetry from {telemetry.DeviceId}");
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
    }
     
}
