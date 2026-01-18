namespace Application.DTO;
public class TelemetryDto
{
    public string DeviceId { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public decimal Temperature { get; set; }
    public decimal Humidity { get; set; }
    public decimal SoilMoisture { get; set; }
}