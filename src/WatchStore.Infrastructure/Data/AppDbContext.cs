using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WatchStore.Core.Entities;

namespace WatchStore.Infrastructure.Data;

public class AppDbContext : IdentityDbContext<AppUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Inventory> Inventories => Set<Inventory>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<OrderStatusLog> OrderStatusLogs => Set<OrderStatusLog>();
    public DbSet<InventoryAdjustment> InventoryAdjustments => Set<InventoryAdjustment>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Product → Inventory: one-to-one
        builder.Entity<Inventory>()
            .HasOne(i => i.Product)
            .WithOne(p => p.Inventory)
            .HasForeignKey<Inventory>(i => i.ProductId);

        // Ignore computed properties (not mapped to DB columns)
        builder.Entity<Inventory>()
            .Ignore(i => i.QuantityAvailable)
            .Ignore(i => i.IsLowStock);

        builder.Entity<OrderItem>()
            .Ignore(oi => oi.Subtotal);

        // Explicit PKs
        builder.Entity<InventoryAdjustment>().HasKey(a => a.AdjustmentId);
        builder.Entity<OrderStatusLog>().HasKey(l => l.LogId);

        // Product: unique SKU and ProductCode
        builder.Entity<Product>()
            .HasIndex(p => p.SKU)
            .IsUnique();
        builder.Entity<Product>()
            .HasIndex(p => p.ProductCode)
            .IsUnique();

        // Customer: unique CustomerCode
        builder.Entity<Customer>()
            .HasIndex(c => c.CustomerCode)
            .IsUnique();

        // Order: decimal precision
        builder.Entity<Order>()
            .Property(o => o.TotalAmount)
            .HasPrecision(18, 2);

        builder.Entity<OrderItem>()
            .Property(oi => oi.UnitPrice)
            .HasPrecision(18, 2);

        builder.Entity<Product>()
            .Property(p => p.CostPrice).HasPrecision(18, 2);
        builder.Entity<Product>()
            .Property(p => p.SalePrice).HasPrecision(18, 2);
    }
}
