namespace Domain.Entities;

public class Telemetry
{
    public Guid id { get; set; }
    public string device_id { get; set; } = String.Empty;
    public decimal? temperature { get; set; }
    public decimal? humidity { get; set; }
    public DateTime timestamp { get; set; }
}
