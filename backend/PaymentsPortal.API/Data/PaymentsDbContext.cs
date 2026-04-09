using Microsoft.EntityFrameworkCore;
using PaymentsPortal.API.Models;

namespace PaymentsPortal.API.Data;

public class PaymentsDbContext(DbContextOptions<PaymentsDbContext> options) : DbContext(options)
{
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<PaymentSequence> PaymentSequences => Set<PaymentSequence>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.ClientRequestId).IsUnique();
            entity.HasIndex(x => x.Reference).IsUnique();
            entity.Property(x => x.Reference).HasMaxLength(32).IsRequired();
            entity.Property(x => x.Currency).HasMaxLength(3).IsRequired();
            entity.Property(x => x.Amount).HasPrecision(18, 2);
            entity.Property(x => x.CreatedAt).IsRequired();
        });

        modelBuilder.Entity<PaymentSequence>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.SequenceDate).IsUnique();
            entity.Property(x => x.SequenceDate).HasMaxLength(8).IsRequired();
        });
    }
}
