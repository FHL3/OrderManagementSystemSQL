using Microsoft.EntityFrameworkCore;
using OrderManagementSystem.Data;
using OrderManagementSystem.Models;
using OrderManagementSystem.Repositiories.Interfaces;

namespace OrderManagementSystem.Repositiories
{
    public class ProductRepository : IProductRepository
    {
        private readonly OrderManagementContext _context;
        public ProductRepository(OrderManagementContext orderManagementContext)
        {
            _context = orderManagementContext;
        }
        public async Task<IEnumerable<Product>> GetProductsAsync(CancellationToken cancellationToken)
        {
            return await _context.Products.AsNoTracking().ToListAsync(cancellationToken);
        }
        public async Task<Product> GetProductByIdAsync(int id, CancellationToken cancellationToken)
        {
            return await _context.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        }
        public async Task AddProductAsync(Product p, CancellationToken cancellationToken)
        {
            await _context.Products.AddAsync(p, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }
        public async Task UpdateProductAsync(Product product, CancellationToken cancellationToken)
        {
            var existProduct = await GetProductByIdAsync(product.Id, cancellationToken);

            if (existProduct != null)
            {
                existProduct.Name = product.Name;
                existProduct.IsAvailable = product.IsAvailable;
                existProduct.StockQuantity = product.StockQuantity;
                existProduct.Price = product.Price;

                await _context.SaveChangesAsync(cancellationToken);
            }
        }

        public async Task DeleteProductAsync(int id, CancellationToken cancellationToken)
        {
            var product = await _context.Products.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync(cancellationToken);
            }
        }
    }
}
