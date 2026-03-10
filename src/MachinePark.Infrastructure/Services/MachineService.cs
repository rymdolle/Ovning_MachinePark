using MachinePark.Application.Common;
using MachinePark.Application.Dto;
using MachinePark.Application.Repositories;
using MachinePark.Application.Services;
using MachinePark.Domain.Entities;

namespace MachinePark.Infrastructure.Services;

public class MachineService(IMachineRepository repository) : IMachineService
{
    public async Task<PagedResultDto<MachineDto>> GetPagedAsync(int page, int pageSize, string sort, string order)
    {
        var result = await repository.GetPagedAsync(page, pageSize, sort, order);
        return new PagedResultDto<MachineDto>
        {
            Page = result.Page,
            PageSize = result.PageSize,
            Count = result.Count,
            Total = result.Total,
            Items = result.Items.Select(ToDto).ToList(),
        };
    }

    public async Task<ServiceResult<MachineDto>> GetByIdAsync(Guid id)
    {
        var machine = await repository.FindByIdAsync(id);
        if (machine is null)
            return ServiceResult.Fail<MachineDto>(ServiceError.NotFound);

        return ServiceResult.Success(ToDto(machine));
    }

    public async Task<MachineDto> AddMachineAsync(string name)
    {
        var machine = new Machine { Name = name };
        await repository.AddAsync(machine);
        await repository.SaveChangesAsync();
        return ToDto(machine);
    }

    public async Task<ServiceResult> RemoveMachineAsync(Guid id)
    {
        var machine = await repository.FindByIdAsync(id);
        if (machine is null)
            return ServiceResult.Fail(ServiceError.NotFound);

        await repository.RemoveAsync(machine);
        await repository.SaveChangesAsync();
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> StartMachineAsync(Guid id)
    {
        var machine = await repository.FindByIdAsync(id);
        if (machine is null)
            return ServiceResult.Fail(ServiceError.NotFound);

        machine.IsOnline = true;
        await repository.SaveChangesAsync();
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> StopMachineAsync(Guid id)
    {
        var machine = await repository.FindByIdAsync(id);
        if (machine is null)
            return ServiceResult.Fail(ServiceError.NotFound);

        machine.IsOnline = false;
        await repository.SaveChangesAsync();
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> UpdateMachineDataAsync(Guid id, string data)
    {
        var machine = await repository.FindByIdAsync(id);
        if (machine is null)
            return ServiceResult.Fail(ServiceError.NotFound);

        if (!machine.IsOnline)
            return ServiceResult.Fail(ServiceError.Conflict);

        machine.LastData = data;
        machine.LastUpdated = DateTime.UtcNow;
        await repository.SaveChangesAsync();
        return ServiceResult.Success();
    }

    private static MachineDto ToDto(Machine m) => new()
    {
        Id = m.Id,
        Name = m.Name,
        IsOnline = m.IsOnline,
        LastData = m.LastData,
        LastUpdated = m.LastUpdated,
    };
}
