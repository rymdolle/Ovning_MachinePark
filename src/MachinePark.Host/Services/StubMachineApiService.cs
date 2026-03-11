using MachinePark.Client.Interfaces;
using MachinePark.Client.Models;
using MachinePark.Client.Services;
using MachinePark.Shared.Dto;

namespace MachinePark.Host.Services;

public class StubMachineApiService : IMachineApiService
{
    public Task<PagedResultDto<MachineModel>> GetMachinesAsync(int offset, int count, string? filter = null, string? sort = null, string? order = null)
        => Task.FromResult(new PagedResultDto<MachineModel>());

    public Task<MachineModel?> AddMachineAsync(string name)
        => Task.FromResult<MachineModel?>(null);

    public Task<bool> RemoveMachineAsync(Guid id)
        => Task.FromResult(false);

    public Task<bool> StartMachineAsync(Guid id)
        => Task.FromResult(false);

    public Task<bool> StopMachineAsync(Guid id)
        => Task.FromResult(false);

    public Task<bool> UpdateMachineDataAsync(Guid id, string data)
        => Task.FromResult(false);
}
