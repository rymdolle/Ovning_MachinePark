using MachinePark.Application.Dto;

namespace MachinePark.Application.Services;

public interface IMachineService
{
    List<MachineDto> GetAll();
    void AddMachine(string Name);
    void RemoveMachine(Guid id);
    void StartMachine(Guid id);
    void StopMachine(Guid id);
    void UpdateMachineData(Guid id, string data);
}