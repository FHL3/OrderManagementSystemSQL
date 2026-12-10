using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrderManagementSystem.Data;
using OrderManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace OrderManagementSystem.Controllers
{
    [Route("api/products")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly OrderManagementContext orderManagementContext;

        public ProductsController(OrderManagementContext context)
        {
            orderManagementContext = context;
        }
        // GET: api/<ProductsController>
        [HttpGet]
        public async Task<IEnumerable<Product>> GetProducts()
        {
            return await orderManagementContext.Products.ToListAsync();
        }

        // GET api/<ProductsController>/5
        [HttpGet("{id}")]
        public async Task<Product> GetProduct(int id)
        {
            return await orderManagementContext.Products.FindAsync(id);

        }
        // POST api/<ProductsController>
        [HttpPost]
        public async Task AddProduct(Product product)
        {
            orderManagementContext.Products.Add(product);

            await orderManagementContext.SaveChangesAsync();
        }

        // PUT api/<ProductsController>/5
        [HttpPut]
        public async Task<string> UpdateProduct(Product product)
        {
            var existProd = await orderManagementContext.Products.FirstOrDefaultAsync(p => p.Id == product.Id);

            if (existProd != null)
            {
                existProd.Name = product.Name;
                await orderManagementContext.SaveChangesAsync();
                return "Product successefully updated.";
            }else
            {
                return "Product not found";
            }

            
            
        }

        // DELETE api/<ProductsController>/5
        [HttpDelete("{id}")]
        public async Task<string> DeleteProduct(int id)
        {
            var product = await orderManagementContext.Products.Where(p => p.Id == id).FirstOrDefaultAsync();

            if (product != null)
            {
                orderManagementContext.Products.Remove(product);
                await orderManagementContext.SaveChangesAsync();
                return "Product deleted successfully.";
            }
            else
            {
                return "Product not found.";
            }
        }
    }
}
