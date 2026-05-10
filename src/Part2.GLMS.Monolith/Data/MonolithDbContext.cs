using GLMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Part2.GLMS.Monolith.Data;

public class MonolithDbContext : DbContext
{
    public MonolithDbContext(DbContextOptions<MonolithDbContext> options) : base(options) { }

    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Contract> Contracts => Set<Contract>();
    public DbSet<ServiceRequest> ServiceRequests => Set<ServiceRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Contract>().Property(c => c.Status).HasConversion<string>().HasMaxLength(20);
        modelBuilder.Entity<ServiceRequest>().Property(r => r.Status).HasConversion<string>().HasMaxLength(20);
        modelBuilder.Entity<ServiceRequest>().Property(r => r.CostUsd).HasPrecision(18, 2);
        modelBuilder.Entity<ServiceRequest>().Property(r => r.ExchangeRate).HasPrecision(18, 6);
        modelBuilder.Entity<ServiceRequest>().Property(r => r.LocalCostZar).HasPrecision(18, 2);
        modelBuilder.Entity<Contract>().HasIndex(c => new { c.Status, c.StartDate, c.EndDate });
    }
}
