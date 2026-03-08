namespace MachinePark.Domain.Entities;

public class Machine
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string Name { get; set; }
    public bool IsOnline { get; set; }
    public string? LastData { get; set; }
    public DateTime? LastUpdated { get; set; }
}
