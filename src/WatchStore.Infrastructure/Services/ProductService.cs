using Microsoft.EntityFrameworkCore;
using WatchStore.Core.Entities;
using WatchStore.Core.Enums;
using WatchStore.Core.Interfaces;
using WatchStore.Infrastructure.Data;

namespace WatchStore.Infrastructure.Services;

public class ProductService : IProductService
{
    private readonly AppDbContext _db;

    public ProductService(AppDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Creates a new product with auto-generated code, initializes inventory,
    /// and logs an InitialStock adjustment for audit trail.
    /// </summary>
    public async Task<Product> CreateProductAsync(Product product, int initialQuantity, int lowStockThreshold, string userId)
    {
        // Auto-generate product code
        product.ProductCode = await GenerateNextProductCodeAsync();
        product.CreatedAt = DateTime.UtcNow;
        product.IsActive = true;

        _db.Products.Add(product);
        await _db.SaveChangesAsync();

        // Create inventory record with initial stock
        var inventory = new Inventory
        {
            ProductId = product.ProductId,
            QuantityOnHand = initialQuantity,
            QuantityReserved = 0,
            LowStockThreshold = lowStockThreshold,
            LastUpdatedAt = DateTime.UtcNow
        };

        _db.Inventories.Add(inventory);

        // Log the initial stock adjustment for audit
        if (initialQuantity > 0)
        {
            var adjustment = new InventoryAdjustment
            {
                ProductId = product.ProductId,
                AdjustmentType = AdjustmentType.InitialStock,
                QuantityDelta = initialQuantity,
                AdjustedByUserId = userId,
                Reason = $"مخزون أولي عند إضافة المنتج — {product.Name}",
                AdjustedAt = DateTime.UtcNow
            };
            _db.InventoryAdjustments.Add(adjustment);
        }

        await _db.SaveChangesAsync();
        return product;
    }

    public async Task<Product> UpdateProductAsync(Product product)
    {
        _db.Products.Update(product);
        await _db.SaveChangesAsync();
        return product;
    }

    public async Task<List<Product>> GetAllActiveAsync()
    {
        return await _db.Products
            .Where(p => p.IsActive)
            .OrderBy(p => p.Brand)
            .ThenBy(p => p.Name)
            .ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int productId)
    {
        return await _db.Products
            .Include(p => p.Inventory)
            .FirstOrDefaultAsync(p => p.ProductId == productId);
    }

    /// <summary>
    /// Generates the next sequential product code (PRD-0001, PRD-0002, etc.)
    /// </summary>
    public async Task<string> GenerateNextProductCodeAsync()
    {
        var lastCode = await _db.Products
            .Where(p => p.ProductCode.StartsWith("PRD-"))
            .OrderByDescending(p => p.ProductCode)
            .Select(p => p.ProductCode)
            .FirstOrDefaultAsync();

        int nextNumber = 1;
        if (lastCode != null && lastCode.StartsWith("PRD-"))
        {
            var numPart = lastCode.Substring(4);
            if (int.TryParse(numPart, out int parsed))
                nextNumber = parsed + 1;
        }

        return $"PRD-{nextNumber:D4}";
    }
}
