using Microsoft.EntityFrameworkCore;
using PropertyManager.Simple.Models;

namespace PropertyManager.Simple.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<PropertyItem> PropertyItems => Set<PropertyItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PropertyItem>(entity =>
        {
            entity.ToTable("property_items");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Id).HasColumnName("id");
            entity.Property(item => item.Name).HasColumnName("name").HasMaxLength(200).IsRequired();
            entity.Property(item => item.Category).HasColumnName("category").HasMaxLength(100).IsRequired();
            entity.Property(item => item.Cost).HasColumnName("cost").HasColumnType("numeric(18,2)");
        });
    }
}
