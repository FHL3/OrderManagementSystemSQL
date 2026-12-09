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
        public async Task PostOrderItem(OrderItem orderit)
        {
            _context.OrderItems.Add(orderit);

            await _context.SaveChangesAsync();
        }

        // PUT api/<OrderItemsController>/5
        [HttpPut("{id}")]
        public async Task PutOrderItem(int id, OrderItem orderit)
        {
            if (id == orderit.Id)
            {
                _context.Entry(orderit).State = EntityState.Modified;

                await _context.SaveChangesAsync();
            }
        }

        // DELETE api/<OrderItemsController>/
        [HttpDelete("{id}")]
        public async Task DeleteOrderItem(int id)
        {
            var ordr = _context.OrderItems.Find(id);

            if (ordr != null)
            {
                _context.OrderItems.Remove(ordr);
                await _context.SaveChangesAsync();

            }
        }
    }
}
