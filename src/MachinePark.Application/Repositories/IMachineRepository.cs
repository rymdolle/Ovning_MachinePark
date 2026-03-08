using MachinePark.Domain.Entities;

namespace MachinePark.Application.Repositories;

public interface IMachineRepository
{
    Task<List<Machine>> GetAllAsync();
    Task<Machine?> FindByIdAsync(Guid id);
    Task<bool> ExistsByIdAsync(Guid id);
    Task AddAsync(Machine machine);
    Task RemoveAsync(Machine machine);
    Task SaveChangesAsync();
}
