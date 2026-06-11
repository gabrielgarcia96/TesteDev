using Microsoft.EntityFrameworkCore;
using SabemiTec.Domain.Entities;

namespace SabemiTec.Infrastructure.Db;

public class AppContextDb(DbContextOptions<AppContextDb> options) : DbContext(options)
{
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<ContractStatus> ContractStatuses => Set<ContractStatus>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Payment>(entity =>
        {
            entity.ToTable("payment_events");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.TransactionId).HasMaxLength(100);
            entity.Property(x => x.ContractId).HasMaxLength(100);
            entity.Property(x => x.BankStatus).HasMaxLength(50);
            entity.Property(x => x.ProcessingStatus).IsRequired().HasMaxLength(20);
            entity.Property(x => x.RawPayload).IsRequired().HasColumnType("jsonb");
            entity.Property(x => x.ErrorMessage).HasMaxLength(500);
            entity.Property(x => x.Value).HasPrecision(18, 2);
            entity.HasIndex(x => x.TransactionId)
                .IsUnique()
                .HasDatabaseName("ux_payment_events_transaction_id");
            entity.HasIndex(x => new { x.ProcessingStatus, x.CreatedAt });
        });

        modelBuilder.Entity<ContractStatus>(entity =>
        {
            entity.ToTable("contract_status");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ContractId).IsRequired().HasMaxLength(100);
            entity.Property(x => x.LastStatus).IsRequired().HasMaxLength(50);
            entity.Property(x => x.LastValue).HasPrecision(18, 2);
            entity.HasIndex(x => x.ContractId)
                .IsUnique()
                .HasDatabaseName("ux_contract_status_contract_id");
        });
    }
}
