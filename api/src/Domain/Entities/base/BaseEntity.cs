namespace Domain.Entities;

public class BaseEntity
{
    public Guid id { get; set; }
    public DateTime created_at { get; set; }
    public Guid? created_by { get; set; }
    public DateTime updated_at { get; set; }
    public Guid? updated_by { get; set; }
    public DateTime deleted_at { get; set; }
    public Guid? deleted_by { get; set; }
    public bool deleted { get; set; } = false;
}

