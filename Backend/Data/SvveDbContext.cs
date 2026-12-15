using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Data;

public class SvveDbContext(DbContextOptions<SvveDbContext> options) : DbContext(options)
{
    public DbSet<Benutzer> Benutzer => Set<Benutzer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SvveDbContext).Assembly);
    }
}
