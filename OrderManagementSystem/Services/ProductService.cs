using OrderManagementSystem.Models;
using OrderManagementSystem.Repositiories;
using OrderManagementSystem.Repositiories.Interfaces;
using OrderManagementSystem.Services.Interfaces;

namespace OrderManagementSystem.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _prepository;
        public ProductService(IProductRepository product)
        {
            _prepository = product;
        }
        public async Task<IEnumerable<Product>> GetProductsAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var customers = await _prepository.GetProductsAsync(cancellationToken);
                if (customers.Any())
                {
                    return customers;
                }
                return new List<Product>();
            }
            catch (Exception ex)
            {
                throw new Exception($"Class: {nameof(ProductService)} Method: {nameof(GetProductsAsync)} Message: {ex.Message}");
            }
        }

        public async Task<Product> GetProductByIdAsync(int id, CancellationToken cancellationToken)
        {
            try
            {
                var product = await _prepository.GetProductByIdAsync(id, cancellationToken);
                if (product != null)
                {
                    return product;
                }
                return null;

            }
            catch (Exception ex)
            {
                throw new Exception($"Class: {nameof(ProductService)} Method: {nameof(GetProductByIdAsync)} Message: {ex.Message}", ex);
            }
        }
        public async Task AddProductAsync(Product product, CancellationToken cancellationToken)
        {
            try
            {
                await _prepository.AddProductAsync(product, cancellationToken);
            }
            catch (Exception ex)
            {

                throw new Exception($"Class: {nameof(ProductService)} Method: {nameof(AddProductAsync)} Message: {ex.Message}");
            }
        }
        public async Task UpdateProductAsync(Product product, CancellationToken cancellationToken)
        {
            try
            {
                await _prepository.UpdateProductAsync(product, cancellationToken);
            }
            catch (Exception ex)
            {

                throw new Exception($"Class: {nameof(ProductService)} Method: {nameof(UpdateProductAsync)} Message: {ex.Message}");
            }
        }
        public async Task DeleteProductAsync(int id, CancellationToken cancellationToken)
        {
            try
            {
                await _prepository.DeleteProductAsync(id, cancellationToken);
            }
            catch (Exception ex)
            {

                throw new Exception($"Class: {nameof(ProductService)} Method: {nameof(DeleteProductAsync)} Message: {ex.Message}");
            }
        }
        public async Task<bool> CheckAvailableAsync(int id, CancellationToken cancellationToken)
        {
            var product = await _prepository.GetProductByIdAsync(id, cancellationToken);
            if (product == null)
            {
                return false;
            }
            return product.IsAvailable && product.StockQuantity > 0;
        }
        
    }
}
