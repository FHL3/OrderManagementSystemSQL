using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrderManagementSystem.Data;
using OrderManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace OrderManagementSystem.Controllers
{
    [Route("api/orders")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly OrderManagementContext _context;
        public OrdersController(OrderManagementContext orderManagementContext)
        {
            _context = orderManagementContext;
        }

        // GET: api/<OrdersController>
        [HttpGet]
        public async Task<IEnumerable<Order>> GetOrders()
        {
            return await _context.Orders.ToListAsync();
        }

        // GET api/<OrdersController>/5
        [HttpGet("{id}")]
        public async Task<Order> GetOrder(int id)
        {
            return await _context.Orders.FindAsync(id);
        }

        // POST api/<OrdersController>
        [HttpPost]
        public async Task<string> AddOrder(Order order)
        {
            _context.Orders.Add(order);

            await _context.SaveChangesAsync();

            return "Order added succesfully";
        }
        
        // PUT api/<OrdersController>/5
        [HttpPut]
        public async Task<string> UpdateOrder(Order order)
        {
            var existOrder = await _context.Orders.FirstOrDefaultAsync();

            if (existOrder != null)
            {
                existOrder.CustomerId = order.CustomerId;
                await _context.SaveChangesAsync();
                return "Order successfully updated";
            }
            else
            {
                return "Order not found";
            }
        }

        // DELETE api/<OrdersController>/
        [HttpDelete("{id}")]
        public async Task<string> DeleteOrder(int id)
        {
            var ordr = await _context.Orders.Where(o => o.Id == id).FirstOrDefaultAsync();

            if (ordr != null)
            {
                _context.Orders.Remove(ordr);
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
