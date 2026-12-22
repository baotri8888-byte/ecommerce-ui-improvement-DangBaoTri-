using Microsoft.EntityFrameworkCore;
using QLChiTieu.Models.Entities;

namespace QLChiTieu.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("Categories");
            entity.HasKey(c => c.Id);

            entity.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(c => c.Type)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20);

            entity.Property(c => c.Description)
                .HasMaxLength(250);

            entity.Property(c => c.IsDefault)
                .IsRequired();

            entity.Property(c => c.IsActive)
                .IsRequired();

            entity.HasIndex(c => new { c.Name, c.Type })
                .IsUnique();
        });

        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.ToTable("Transactions");
            entity.HasKey(t => t.Id);

            entity.Property(t => t.Title)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(t => t.Amount)
                .IsRequired()
                .HasPrecision(18, 2);

            entity.Property(t => t.Type)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20);

            entity.Property(t => t.Category)
                .HasMaxLength(100);

            entity.Property(t => t.TransactionDate)
                .IsRequired();

            entity.Property(t => t.Note)
                .HasMaxLength(500);

            entity.Property(t => t.CreatedAt)
                .IsRequired();

            entity.HasIndex(t => t.TransactionDate);
            entity.HasIndex(t => t.Type);
            entity.HasIndex(t => t.Category);
        });
    }
}
