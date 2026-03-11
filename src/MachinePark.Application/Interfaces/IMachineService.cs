using MachinePark.Application.Common;
using MachinePark.Shared.Dto;

namespace MachinePark.Application.Interfaces;

public interface IMachineService
{
    Task<PagedResultDto<MachineDto>> GetPagedAsync(int offset, int count, string? filter, string? sort, string? order);
    Task<ServiceResult<MachineDto>> GetByIdAsync(Guid id);
    Task<MachineDto> AddMachineAsync(string name);
    Task<ServiceResult> RemoveMachineAsync(Guid id);
    Task<ServiceResult> StartMachineAsync(Guid id);
    Task<ServiceResult> StopMachineAsync(Guid id);
    Task<ServiceResult> UpdateMachineDataAsync(Guid id, string data);
}
