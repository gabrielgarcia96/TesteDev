using Microsoft.EntityFrameworkCore;
using SabemiTec.Domain.Entities;

namespace SabemiTec.Infrastructure.Db;

public class AppContextDb : DbContext
{
    
    public DbSet<Payment> Payment { get; set; }
    public DbSet<ContractStatus> ContractStatuses { get; set; }

    public AppContextDb(DbContextOptions<AppContextDb> options) : base(options) {}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.ToTable("payment_events");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.TransactionId)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(x => x.ContractId)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(x => x.Status)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(x => x.Value)
                .HasColumnType("decimal(18,2)");

            entity.HasIndex(x => x.TransactionId)
                .IsUnique();
        });

        modelBuilder.Entity<ContractStatus>(entity =>
        {
            entity.ToTable("contract_status");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.ContractId)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(x => x.LastStatus)
                .HasMaxLength(50);

            entity.Property(x => x.LastValue)
                .HasColumnType("decimal(18,2)");

            entity.HasIndex(x => x.ContractId)
                .IsUnique();
        });
    }
}
