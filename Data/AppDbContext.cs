using Microsoft.EntityFrameworkCore;
using InventoryApp.Models;

namespace InventoryApp.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.SKU).IsUnique();
            entity.Property(e => e.Price).HasPrecision(18, 2);
        });

        // Seed data
        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Wireless Keyboard", Category = "Electronics", SKU = "ELEC-001", Price = 79.99m, Quantity = 45, Supplier = "TechSupply Co.", Description = "Ergonomic wireless keyboard with backlight", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Product { Id = 2, Name = "USB-C Hub 7-Port", Category = "Electronics", SKU = "ELEC-002", Price = 49.99m, Quantity = 8, Supplier = "TechSupply Co.", Description = "7-port USB-C hub with HDMI and SD card", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Product { Id = 3, Name = "Standing Desk Mat", Category = "Furniture", SKU = "FURN-001", Price = 39.95m, Quantity = 0, Supplier = "OfficePlus", Description = "Anti-fatigue mat for standing desks", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Product { Id = 4, Name = "Notebook A5 Pack", Category = "Stationery", SKU = "STAT-001", Price = 12.50m, Quantity = 200, Supplier = "PaperWorld", Description = "Pack of 5 A5 lined notebooks", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Product { Id = 5, Name = "Monitor Arm", Category = "Furniture", SKU = "FURN-002", Price = 89.00m, Quantity = 22, Supplier = "OfficePlus", Description = "Adjustable single monitor arm", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
        );
    }
}
