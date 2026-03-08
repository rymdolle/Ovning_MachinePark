using MachinePark.Client.Models;

namespace MachinePark.Client.Services;

public interface IMachineApiService
{
    Task<List<MachineModel>> GetAllMachinesAsync();
    Task<MachineModel?> AddMachineAsync(string name);
    Task<bool> RemoveMachineAsync(Guid id);
    Task<bool> StartMachineAsync(Guid id);
    Task<bool> StopMachineAsync(Guid id);
    Task<bool> UpdateMachineDataAsync(Guid id, string data);
}
