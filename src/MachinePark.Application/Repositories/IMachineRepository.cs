using MachinePark.Application.Common;
using MachinePark.Domain.Entities;

namespace MachinePark.Application.Repositories;

public interface IMachineRepository
{
    Task<Machine?> FindByIdAsync(Guid id);
    Task<bool> ExistsByIdAsync(Guid id);
    Task AddAsync(Machine machine);
    Task RemoveAsync(Machine machine);
    Task SaveChangesAsync();
    Task<PagedResult<Machine>> GetPagedAsync(int offset, int count, string? filter, string? sort, string? order);
}
