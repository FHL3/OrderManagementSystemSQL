using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderManagementSystem.Data;
using OrderManagementSystem.Models;
using OrderManagementSystem.Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace OrderManagementSystem.Controllers
{
    [Route("api/orderitems")]
    [ApiController]
    public class OrdersItemsController : ControllerBase
    {
        private readonly OrderItemService _orderitemService;
        public OrdersItemsController(OrderItemService orderItemService)
        {
            _orderitemService = orderItemService;
        }
        // GET: api/<OrderItemsController>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderItem>>> GetOrderItems(CancellationToken cancellationToken)
        {
            var oi =  await _orderitemService.GetOrderItemAsync(cancellationToken);

            return Ok(oi);
        }

        // GET api/<OrderItemsController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<OrderItem>> GetOrderItem(int id, CancellationToken cancellationToken)
        {
            var oi =  await _orderitemService.GetOrderItemByIdAsync(id, cancellationToken);
            if (oi == null)
            {
                return NotFound();
            }
            return Ok();
        }

        // POST api/<OrderItemsController>
        [HttpPost]
        public async Task<IActionResult> AddOrderItem(OrderItem orderit, CancellationToken cancellationToken)
        {
            await _orderitemService.AddOrderItemAsync(orderit, cancellationToken);

            return CreatedAtAction(nameof(OrderItem), orderit);
         }

        // PUT api/<OrderItemsController>/5
        [HttpPut]
        public async Task<IActionResult> UpdateOrderItem(OrderItem orderit, CancellationToken  cancellationToken)
        {
            var ExistOrderItem = await _orderitemService.GetOrderItemByIdAsync(orderit.Id, cancellationToken);

            if (ExistOrderItem == null)
            {
                return NotFound();
            }
            await _orderitemService.UpdateOrderItemAsync(orderit, cancellationToken);
            return Ok();
        }

        // DELETE api/<OrderItemsController>/
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrderItem(int id, CancellationToken cancellationToken)
        {
            var ExistOrderItem = await _orderitemService.GetOrderItemByIdAsync(id, cancellationToken);

            if (ExistOrderItem == null)
            {
                return NotFound();
            }

            await _orderitemService.DeleteOrderItemAsync(id, cancellationToken);

            return Ok();
        }
    }
}
