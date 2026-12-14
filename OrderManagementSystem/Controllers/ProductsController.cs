using Microsoft.AspNetCore.Mvc;
using OrderManagementSystem.Models;
using OrderManagementSystem.Services;

namespace OrderManagementSystem.Controllers
{
    [Route("api/products")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ProductService _productService;

        public ProductsController(ProductService productService)
        {
            _productService = productService;
        }
        // GET: api/<ProductsController>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts(CancellationToken cancellationToken)
        {
            var products = await _productService.GetProductsAsync(cancellationToken);
            return Ok(products);
        }

        // GET api/<ProductsController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetProduct(int id, CancellationToken cancellationToken)
        {
            var product = await _productService.GetProductByIdAsync(id, cancellationToken);
            if (product == null)
            {
                return NotFound("Product not found");
            }

            return Ok(product);
        }
        // POST api/<ProductsController>
        [HttpPost]
        public async Task<IActionResult> AddProduct(Product product, CancellationToken cancellationToken)
        {
            await _productService.AddProductAsync(product, cancellationToken);

            return CreatedAtAction(nameof(AddProduct), product);
        }

        // PUT api/<ProductsController>/5
        [HttpPut]
        public async Task<IActionResult> UpdateProduct(Product product, CancellationToken cancellationToken)
        {
            var existingProduct = await _productService.GetProductByIdAsync(product.Id, cancellationToken);

            if (existingProduct == null)
            {
                return NotFound("Product not found");
            }

            await _productService.UpdateProductAsync(product, cancellationToken);

            return Ok("Product successfully updated");
        }

        // DELETE api/<ProductsController>/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id, CancellationToken cancellationToken)
        {
            var existingProduct = await _productService.GetProductByIdAsync(id, cancellationToken);

            if (existingProduct == null)
            {
                return NotFound("Product not found");
            }

            await _productService.DeleteProductAsync(id, cancellationToken);

            return Ok("Product successfully deleted");
        }
    }
}
