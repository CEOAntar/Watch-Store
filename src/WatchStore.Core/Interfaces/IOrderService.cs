using WatchStore.Core.Entities;
using WatchStore.Core.Enums;

namespace WatchStore.Core.Interfaces;

public interface IOrderService
{
    Task<Order> CreateOrderAsync(Order order, List<OrderItem> items);
    Task<bool> UpdateStatusAsync(int orderId, OrderStatus newStatus, string userId, string? notes = null);
    Task<Order?> GetByIdAsync(int orderId);
    Task<List<Order>> GetAllAsync(OrderChannel? channel = null, OrderStatus? status = null);
    Task<List<Order>> GetTodayOrdersAsync();
    Task<int> GetPendingCountAsync();
}
