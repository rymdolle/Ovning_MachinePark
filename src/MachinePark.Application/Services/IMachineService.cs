using MachinePark.Domain.Entities;

namespace MachinePark.Application.Services;

public interface IMachineService
{
    List<Machine> GetAll();
    void AddMachine(Machine machine);
    void RemoveMachine(Guid id);
    void StartMachine(Guid id);
    void StopMachine(Guid id);
    void UpdateMachineData(Guid id, string data);
}
