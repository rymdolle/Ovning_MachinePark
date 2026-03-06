namespace MachinePark.Domain.Entities;

public class Machine
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string Name { get; set; }
    public bool IsOnline { get; set; } = false;
    public string LastData { get; set; } = string.Empty;
    public DateTime LastUpdated { get; set; } = DateTime.Now;
}
