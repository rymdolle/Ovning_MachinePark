using MachinePark.Domain.ValueObjects;

namespace MachinePark.Domain.Entities;

public class Machine
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public MachineState State { get; set; } = MachineState.Stopped;
}
