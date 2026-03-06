using MachinePark.Application.Dto;
using MachinePark.Application.Services;

namespace MachinePark.Client.Services;

public class MachineService : IMachineService
{
    private readonly List<MachineDto> _machines = [
        new()
        {
            Id = Guid.NewGuid(),
            Name = "Machine 1",
        },
        new()
        {
            Id = Guid.NewGuid(),
            Name = "Machine 2",
        },
        new()
        {
            Id = Guid.NewGuid(),
            Name = "Machine 2",
        },

    ];

    public List<MachineDto> GetAll()
    {
        return _machines;
    }

    public void AddMachine(string name)
    {
        _machines.Add(new MachineDto
        {
            Id = Guid.NewGuid(),
            Name = name,
        });
    }

    public void RemoveMachine(Guid id)
    {
        _machines.RemoveAll(m => m.Id == id);
    }

    public void StartMachine(Guid id)
    {
        var machine = _machines.Find(s => s.Id == id);
        machine?.IsOnline = true;
    }

    public void StopMachine(Guid id)
    {
        var machine = _machines.Find(s => s.Id == id);
        machine?.IsOnline = false;
    }

    public void UpdateMachineData(Guid id, string data)
    {
        var machine = _machines.Find(s => s.Id == id);
        if (machine is null || !machine.IsOnline) return;

        machine.LastData = data;
        machine.LastUpdated = DateTime.Now;
    }
}
