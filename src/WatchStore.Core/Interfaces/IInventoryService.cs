using WatchStore.Core.Entities;
using WatchStore.Core.Enums;

namespace WatchStore.Core.Interfaces;

public interface IInventoryService
{
    Task<bool> ReserveStockAsync(int productId, int quantity, int orderId);
    Task ReleaseStockAsync(int productId, int quantity);
    Task DecrementStockAsync(int productId, int quantity);
    Task AdjustStockAsync(int productId, int delta, AdjustmentType type, string reason, string userId);
    Task<List<Inventory>> GetLowStockItemsAsync();
    Task<Inventory?> GetByProductIdAsync(int productId);
}
