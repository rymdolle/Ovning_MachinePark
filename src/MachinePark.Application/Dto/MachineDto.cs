namespace MachinePark.Application.Dto;

public record MachineDto
{
    public required Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsOnline { get; set; } = false;
    public string LastData { get; set; } = string.Empty;
    public DateTime LastUpdated { get; set; } = DateTime.Now;
}
