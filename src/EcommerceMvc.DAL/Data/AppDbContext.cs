using EcommerceMvc.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace EcommerceMvc.DAL.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();

    // Entities stay free of validation attributes; the database rules live here
    // and the user-facing validation lives on the view models in the PL.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(e =>
        {
            e.HasQueryFilter(c => !c.IsDeleted);
            e.Property(c => c.Name).IsRequired().HasMaxLength(100);

            // Unique only among rows that are not soft-deleted, so a deleted name can be reused.
            e.HasIndex(c => c.Name).IsUnique().HasFilter("\"IsDeleted\" = 0");
        });

        modelBuilder.Entity<Product>(e =>
        {
            e.HasQueryFilter(p => !p.IsDeleted);
            e.Property(p => p.Name).IsRequired().HasMaxLength(150);
            e.Property(p => p.Description).HasMaxLength(1000);
            e.Property(p => p.ImagePath).HasMaxLength(300);
            e.Property(p => p.Price).HasPrecision(18, 2);

            e.HasOne(p => p.Category).WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        ApplyAudit();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        ApplyAudit();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    /// <summary>Stamps CreatedAt/ModifiedAt and turns Remove() into a soft delete.</summary>
    private void ApplyAudit()
    {
        var now = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = now;
                    break;
                case EntityState.Modified:
                    entry.Entity.ModifiedAt = now;
                    break;
                case EntityState.Deleted:
                    entry.State = EntityState.Modified;
                    entry.Entity.IsDeleted = true;
                    entry.Entity.ModifiedAt = now;
                    break;
            }
        }
    }
}
