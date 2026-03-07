using MachinePark.Client.Models;

namespace MachinePark.Client.Services;

public class MachineService
{
    public event Action? OnChange;

    private readonly List<MachineModel> _machines = [
        new()
        {
            Id = Guid.NewGuid(),
            Name = "Machine 1",
            IsOnline =  false,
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
            IsOnline = true,
        },

    ];

    public List<MachineModel> GetAll()
    {
        return _machines;
    }

    public void AddMachine(MachineModel machine)
    {
        _machines.Add(new MachineModel
        {
            Id = Guid.NewGuid(),
            Name = machine.Name,
        });
        OnChange?.Invoke();
    }

    public void RemoveMachine(Guid id)
    {
        _machines.RemoveAll(m => m.Id == id);
        OnChange?.Invoke();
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
