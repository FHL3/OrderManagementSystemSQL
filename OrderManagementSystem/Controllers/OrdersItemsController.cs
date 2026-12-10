using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderManagementSystem.Data;
using OrderManagementSystem.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace OrderManagementSystem.Controllers
{
    [Route("api/orderitems")]
    [ApiController]
    public class OrdersItemsController : ControllerBase
    {
        private readonly OrderManagementContext _context;
        public OrdersItemsController(OrderManagementContext context)
        {
            _context = context;
        }
        // GET: api/<OrderItemsController>
        [HttpGet]
        public async Task<IEnumerable<OrderItem>> GetOrderItems()
        {
            return await _context.OrderItems.ToListAsync();
        }

        // GET api/<OrderItemsController>/5
        [HttpGet("{id}")]
        public async Task<OrderItem> GetOrderItem(int id)
        {
            return await _context.OrderItems.FindAsync(id);
        }

        // POST api/<OrderItemsController>
        [HttpPost]
        public async Task<string> AddOrderItem(OrderItem orderit)
        {
            _context.OrderItems.Add(orderit);

            await _context.SaveChangesAsync();

            return "OrderItem added successfully";
        }

        // PUT api/<OrderItemsController>/5
        [HttpPut("{id}")]
        public async Task<string> UpdateOrderItem(int id, OrderItem orderit)
        {
            _context.Entry(orderit).State = EntityState.Modified;

            await _context.SaveChangesAsync();
            return "OrderItem updated successfully";
        }

        // DELETE api/<OrderItemsController>/
        [HttpDelete("{id}")]
        public async Task<string> DeleteOrderItem(int id)
        {
            var ordIO = await _context.OrderItems.Where(o => o.Id == id).FirstOrDefaultAsync();

            if (ordIO != null)
            {
                _context.OrderItems.Remove(ordIO);
                await _context.SaveChangesAsync();
                return "Order deleted successfully";
            }
            else
            {
                return "Order not found.";
            }
        }
    }
}
