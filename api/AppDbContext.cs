using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Staff> Staff => Set<Staff>();

    public DbSet<Station> Stations => Set<Station>();

    public DbSet<Verification> Verifications => Set<Verification>();

}