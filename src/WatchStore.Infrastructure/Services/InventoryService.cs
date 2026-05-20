using Microsoft.EntityFrameworkCore;
using WatchStore.Core.Entities;
using WatchStore.Core.Enums;
using WatchStore.Core.Interfaces;
using WatchStore.Infrastructure.Data;

namespace WatchStore.Infrastructure.Services;

public class InventoryService : IInventoryService
{
    private readonly AppDbContext _db;

    public InventoryService(AppDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Reserves stock atomically. Returns false if insufficient quantity.
    /// Uses a transaction to prevent race conditions.
    /// </summary>
    public async Task<bool> ReserveStockAsync(int productId, int quantity, int orderId)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();
        try
        {
            // Row-level lock with UPDLOCK to prevent concurrent overselling
            var inventory = await _db.Inventories
                .FromSqlRaw("SELECT * FROM Inventories WITH (UPDLOCK) WHERE ProductId = {0}", productId)
                .FirstOrDefaultAsync();

            if (inventory == null) return false;

            int available = inventory.QuantityOnHand - inventory.QuantityReserved;
            if (available < quantity) return false;

            inventory.QuantityReserved += quantity;
            inventory.LastUpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            await transaction.CommitAsync();
            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    /// <summary>
    /// Releases a reservation when an order is cancelled.
    /// </summary>
    public async Task ReleaseStockAsync(int productId, int quantity)
    {
        var inventory = await _db.Inventories.FirstOrDefaultAsync(i => i.ProductId == productId);
        if (inventory == null) return;

        inventory.QuantityReserved = Math.Max(0, inventory.QuantityReserved - quantity);
        inventory.LastUpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }

    /// <summary>
    /// Permanently decrements stock when an order is completed.
    /// </summary>
    public async Task DecrementStockAsync(int productId, int quantity)
    {
        var inventory = await _db.Inventories.FirstOrDefaultAsync(i => i.ProductId == productId);
        if (inventory == null) return;

        inventory.QuantityOnHand = Math.Max(0, inventory.QuantityOnHand - quantity);
        inventory.QuantityReserved = Math.Max(0, inventory.QuantityReserved - quantity);
        inventory.LastUpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }

    /// <summary>
    /// Manual stock adjustment with full audit trail.
    /// </summary>
    public async Task AdjustStockAsync(int productId, int delta, AdjustmentType type, string reason, string userId)
    {
        var inventory = await _db.Inventories.FirstOrDefaultAsync(i => i.ProductId == productId);
        if (inventory == null) return;

        inventory.QuantityOnHand = Math.Max(0, inventory.QuantityOnHand + delta);
        inventory.LastUpdatedAt = DateTime.UtcNow;

        var adjustment = new InventoryAdjustment
        {
            ProductId = productId,
            AdjustmentType = type,
            QuantityDelta = delta,
            AdjustedByUserId = userId,
            Reason = reason,
            AdjustedAt = DateTime.UtcNow
        };

        _db.InventoryAdjustments.Add(adjustment);
        await _db.SaveChangesAsync();
    }

    public async Task<List<Inventory>> GetLowStockItemsAsync()
    {
        var all = await _db.Inventories.Include(i => i.Product).ToListAsync();
        return all.Where(i => i.IsLowStock && i.Product.IsActive).ToList();
    }

    public async Task<Inventory?> GetByProductIdAsync(int productId)
    {
        return await _db.Inventories
            .Include(i => i.Product)
            .FirstOrDefaultAsync(i => i.ProductId == productId);
    }
}
