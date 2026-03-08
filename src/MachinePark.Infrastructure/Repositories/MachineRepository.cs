using MachinePark.Domain.Entities;
using MachinePark.Infrastructure.Persistence;
using MachinePark.Application.Repositories;
using Microsoft.EntityFrameworkCore;

namespace MachinePark.Infrastructure.Repositories;

public class MachineRepository(ApplicationDbContext db) : IMachineRepository
{
    public Task<List<Machine>> GetAllAsync()
        => db.Machines.ToListAsync();

    public Task<Machine?> FindByIdAsync(Guid id)
        => db.Machines.FindAsync(id).AsTask();

    public Task<bool> ExistsByIdAsync(Guid id)
        => db.Machines.AnyAsync(m => m.Id == id);

    public async Task AddAsync(Machine machine)
        => await db.Machines.AddAsync(machine);

    public Task RemoveAsync(Machine machine)
    {
        db.Machines.Remove(machine);
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync()
        => db.SaveChangesAsync();
}
