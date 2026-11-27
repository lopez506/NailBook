using Microsoft.EntityFrameworkCore;
using NailBook.Domain.Entities;

namespace NailBook.Infrastructure.Persistence;

public class NailBookDbContext(DbContextOptions<NailBookDbContext> options) : DbContext(options)
{
    public DbSet<ServiceCategory> ServiceCategories => Set<ServiceCategory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Required by the double-booking exclusion constraint (02-arquitectura, rule 2).
        modelBuilder.HasPostgresExtension("btree_gist");

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(NailBookDbContext).Assembly);
    }
}