using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderManagementSystem.Data;
using OrderManagementSystem.Models;
using OrderManagementSystem.Services;

namespace OrderManagementSystem.Controllers
{
    [Route("api/orders")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly OrderService _orderService;
        public OrdersController(OrderService orderService)
        {
            _orderService = orderService;
        }

        // GET: api/<OrdersController>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Order>>> GetOrders(CancellationToken cancellationToken)
        {
            var orders = await _orderService.GetOrdersAsync(cancellationToken);

            return Ok(orders);
        }

        // GET api/<OrdersController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Order>> GetOrder(int id, CancellationToken cancellationToken)
        {
           var orders =  await _orderService.GetOrderByIdAsync(id, cancellationToken);
            if (orders == null)
            {
                return NotFound("Order not found");
            }
            return Ok(orders);
        }

        // POST api/<OrdersController>
        [HttpPost]
        public async Task<IActionResult> AddOrder(Order order, CancellationToken cancellationToken)
        {
            await _orderService.AddOrderAsync(order, cancellationToken);
            return CreatedAtAction(nameof(AddOrder), order);
        }
        
        // PUT api/<OrdersController>/5
        [HttpPut]
        public async Task<IActionResult> UpdateOrder(Order order, CancellationToken cancellationToken)
        {
            var existOrder = await _orderService.GetOrderByIdAsync(order.Id, cancellationToken);

            if (existOrder == null)
            {
                return NotFound("Order not found.");
            }
            await _orderService.UpdateOrderAsync(order, cancellationToken);

            return Ok("Order successfully updated.");
           
        }

        // DELETE api/<OrdersController>/
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(int id, CancellationToken cancellationToken)
        {
            var existOrder = await _orderService.GetOrderByIdAsync(id, cancellationToken);

            if (existOrder == null)
            {
                return NotFound();
            }
            await _orderService.DeleteOrderAsync(id, cancellationToken);

            return Ok();
        }
    }
}
