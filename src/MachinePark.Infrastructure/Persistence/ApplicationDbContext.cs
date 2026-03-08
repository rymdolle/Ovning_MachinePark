using MachinePark.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MachinePark.Infrastructure.Persistence;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options)
{
    public DbSet<Machine> Machines { get; set; }
}
