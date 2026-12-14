using OrderManagementSystem.Models;

namespace OrderManagementSystem.Services.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetProductsAsync(CancellationToken cancellationToken);

        Task<Product?> GetProductByIdAsync(int id, CancellationToken cancellationToken);

        Task AddProductAsync(Product product, CancellationToken cancellationToken);

        Task UpdateProductAsync(Product product, CancellationToken cancellationToken);

        Task DeleteProductAsync(int id, CancellationToken cancellationToken);
    }
}
