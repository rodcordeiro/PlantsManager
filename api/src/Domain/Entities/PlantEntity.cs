using Domain.Enums;

namespace Domain.Entities;

public class Plant : BaseEntity
{
    public string name { get; set; }
    public string? scientific_name { get; set; }
    public SolarLightEnum solar_light { get; set; }
    public decimal humidity_percent { get; set; }
    public DateTime last_fertilization { get; set; }
} 