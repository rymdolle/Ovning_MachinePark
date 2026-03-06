namespace MachinePark.Application.Dto;

public record MachineDto
{
    public required Guid Id { get; set; }
    public required string State { get; set; }
}
