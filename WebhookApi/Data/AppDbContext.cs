using Microsoft.EntityFrameworkCore;
using WebhookApi.Models;

namespace WebhookApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Transaction> Transactions => Set<Transaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.HasIndex(e => e.TransactionId).IsUnique();
            entity.Property(e => e.TransactionId).HasMaxLength(100);
            entity.Property(e => e.Currency).HasMaxLength(3);
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.RiskLevel).HasMaxLength(10);
            entity.Property(e => e.Amount).HasColumnType("numeric(18,2)");
            entity.Property(e => e.Fee).HasColumnType("numeric(18,4)");
        });
    }
}
