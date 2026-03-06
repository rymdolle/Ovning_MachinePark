namespace MachinePark.Client.Models;

public class MachineModel
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string Name { get; set; }
    public string Status => IsOnline ? "Online" : "Offline";
    public bool IsOnline { get; set; }
    public string LastData { get; set; } = string.Empty;
    public DateTime? LastUpdated { get; set; }
}
