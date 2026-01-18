namespace Domain.Entities;

public class Device : BaseEntity
{
    public string device_id { get; set; } = String.Empty;
    public Guid? plant_id { get; set; }

}
