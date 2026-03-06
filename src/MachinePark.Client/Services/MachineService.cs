using MachinePark.Application.Dto;
using MachinePark.Application.Services;
using MachinePark.Domain.Entities;

namespace MachinePark.Client.Services;

public class MachineService : IMachineService
{
    private List<Machine> _machines = [];

    public List<MachineDto> GetAll()
    {
        throw new NotImplementedException();
    }

    public void AddMachine()
    {
        throw new NotImplementedException();
    }

    public void RemoveMachine(Guid id)
    {
        throw new NotImplementedException();
    }

    public void StartMachine(Guid id)
    {
        throw new NotImplementedException();
    }

    public void StopMachine(Guid id)
    {
        throw new NotImplementedException();
    }

    public void UpdateMachineData(Guid id, MachineDto data)
    {
        throw new NotImplementedException();
    }
}
