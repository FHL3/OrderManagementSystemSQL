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
        [HttpPut]
        public async Task<string> UpdateOrderItem(OrderItem orderit)
        {
            var existOrdIO = await _context.OrderItems.FirstOrDefaultAsync(i => i.Id == orderit.Id);
            if(existOrdIO != null)
            {
                existOrdIO.Quantity = orderit.Quantity;
                existOrdIO.OrderId = orderit.OrderId;
                existOrdIO.ProductId = orderit.ProductId;
                await _context.SaveChangesAsync();

                return "OrderItem successfully updated";
            }
            else
            {
                return "OrderItem not found";
            }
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
