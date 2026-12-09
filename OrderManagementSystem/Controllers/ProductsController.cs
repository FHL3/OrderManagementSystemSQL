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
        public async Task PostProduct(Product product)
        {
            orderManagementContext.Products.Add(product);

            await orderManagementContext.SaveChangesAsync();
        }

        // PUT api/<ProductsController>/5
        [HttpPut("{id}")]
        public async Task PutProduct(int id, Product product)
        {
            if (id == product.Id)
            {
                orderManagementContext.Entry(product).State = EntityState.Modified;

                await orderManagementContext.SaveChangesAsync();
            }
            
        }

        // DELETE api/<ProductsController>/5
        [HttpDelete("{id}")]
        public async Task DeleteProduct(int id)
        {
            var product = orderManagementContext.Products.Find(id);

            if (product != null)
            {
                orderManagementContext.Products.Remove(product);
                await orderManagementContext.SaveChangesAsync();
            }
        }
    }
}
