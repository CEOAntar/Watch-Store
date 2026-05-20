using WatchStore.Core.Entities;

namespace WatchStore.Core.Interfaces;

public interface IProductService
{
    Task<Product> CreateProductAsync(Product product, int initialQuantity, int lowStockThreshold, string userId);
    Task<Product> UpdateProductAsync(Product product);
    Task<List<Product>> GetAllActiveAsync();
    Task<Product?> GetByIdAsync(int productId);
    Task<string> GenerateNextProductCodeAsync();
}
