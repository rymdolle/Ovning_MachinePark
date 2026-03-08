namespace MachinePark.Application.Dto;

public record MachineDto
{
    public required Guid Id { get; set; }
    public required string Name { get; set; }
    public bool IsOnline { get; set; }
    public string? LastData { get; set; }
    public DateTime? LastUpdated { get; set; }
}
