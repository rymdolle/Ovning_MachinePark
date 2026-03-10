using MachinePark.Application.Dto;
using MachinePark.Client.Models;

namespace MachinePark.Client.Services;

public interface IMachineApiService
{
    Task<PagedResultDto<MachineModel>> GetMachinesAsync(int offset, int count, string? filter = null, string? sort = null, string? order = null);
    Task<MachineModel?> AddMachineAsync(string name);
    Task<bool> RemoveMachineAsync(Guid id);
    Task<bool> StartMachineAsync(Guid id);
    Task<bool> StopMachineAsync(Guid id);
    Task<bool> UpdateMachineDataAsync(Guid id, string data);
}
