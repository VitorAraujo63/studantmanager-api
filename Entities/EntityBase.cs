namespace StudentManager.Entities;

public class EntityBase
{
    public int id { get; set; }
    public DateTime createdAt { get; set; }
    public DateTime? removedAt { get; set; }
}