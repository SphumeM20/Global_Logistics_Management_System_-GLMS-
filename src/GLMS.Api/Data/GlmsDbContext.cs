using GLMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GLMS.Api.Data;

public class GlmsDbContext : DbContext
{
    public GlmsDbContext(DbContextOptions<GlmsDbContext> options) : base(options)
    {
    }

    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Contract> Contracts => Set<Contract>();
    public DbSet<ServiceRequest> ServiceRequests => Set<ServiceRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Client>(entity =>
        {
            entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
            entity.Property(e => e.ContactDetails).HasMaxLength(500).IsRequired();
            entity.Property(e => e.Region).HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<Contract>(entity =>
        {
            entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(20).IsRequired();
            entity.Property(e => e.ServiceLevel).HasMaxLength(100).IsRequired();
            entity.Property(e => e.SignedAgreementFileName).HasMaxLength(255);
            entity.Property(e => e.SignedAgreementPath).HasMaxLength(1000);
            entity.HasOne(e => e.Client).WithMany(c => c.Contracts).HasForeignKey(e => e.ClientId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.Status, e.StartDate, e.EndDate });
        });

        modelBuilder.Entity<ServiceRequest>(entity =>
        {
            entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(20).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(1000).IsRequired();
            entity.Property(e => e.CostUsd).HasPrecision(18, 2);
            entity.Property(e => e.ExchangeRate).HasPrecision(18, 6);
            entity.Property(e => e.LocalCostZar).HasPrecision(18, 2);
            entity.HasOne(e => e.Contract).WithMany(c => c.ServiceRequests).HasForeignKey(e => e.ContractId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
