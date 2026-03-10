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

    public async Task<PagedResult<Machine>> GetPagedAsync(int page, int pageSize, string sort, string order)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 0, 100);
        var query = db.Machines.AsQueryable();
        query = sort switch
        {
            "name" when order.Equals("desc", StringComparison.OrdinalIgnoreCase)
                => query.OrderByDescending(m => m.Name),
            "name" => query.OrderBy(m => m.Name),
            "last" when order.Equals("desc", StringComparison.OrdinalIgnoreCase)
                => query.OrderByDescending(m => m.LastUpdated),
            "last" => query.OrderBy(m => m.LastUpdated),
            "online" when order.Equals("desc", StringComparison.OrdinalIgnoreCase)
                => query.OrderByDescending(m => m.IsOnline),
            "online" => query.OrderBy(m => m.IsOnline),
            _ => query
        };
        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
        return new PagedResult<Machine>
        {
            Page = page,
            PageSize = pageSize,
            Count = items.Count,
            Total = totalCount,
            Items = items,
        };
    }
}
