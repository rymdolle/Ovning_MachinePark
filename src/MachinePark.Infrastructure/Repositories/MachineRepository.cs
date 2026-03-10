using MachinePark.Application.Common;
using MachinePark.Domain.Entities;
using MachinePark.Infrastructure.Persistence;
using MachinePark.Application.Repositories;
using Microsoft.EntityFrameworkCore;

namespace MachinePark.Infrastructure.Repositories;

public class MachineRepository(ApplicationDbContext db) : IMachineRepository
{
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

    public async Task<PagedResult<Machine>> GetPagedAsync(int offset, int count, string? filter, string? sort, string? order)
    {
        offset = Math.Max(0, offset);
        count = Math.Clamp(count, 0, 100);
        var query = db.Machines.AsQueryable();
        query = filter switch
        {
            "online" => query.Where(m => m.IsOnline),
            "offline" => query.Where(m => !m.IsOnline),
            _ => query,
        };
        query = sort switch
        {
            "name" when "desc".Equals(order, StringComparison.OrdinalIgnoreCase)
                => query.OrderByDescending(m => m.Name),
            "name" => query.OrderBy(m => m.Name),
            "last" when "desc".Equals(order, StringComparison.OrdinalIgnoreCase)
                => query.OrderByDescending(m => m.LastUpdated),
            "last" => query.OrderBy(m => m.LastUpdated),
            "online" when "desc".Equals(order, StringComparison.OrdinalIgnoreCase)
                => query.OrderByDescending(m => m.IsOnline),
            "online" => query.OrderBy(m => m.IsOnline),
            _ => query
        };
        var totalCount = await query.CountAsync();
        var items = await query
            .Skip(offset)
            .Take(count)
            .ToListAsync();
        return new PagedResult<Machine>
        {
            Offset = offset,
            Count = items.Count,
            Total = totalCount,
            Items = items,
        };
    }
}
