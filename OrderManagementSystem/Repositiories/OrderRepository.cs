using Microsoft.EntityFrameworkCore;
using OrderManagementSystem.Data;
using OrderManagementSystem.Models;
using OrderManagementSystem.Repositiories.Interfaces;

namespace OrderManagementSystem.Repositiories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly OrderManagementContext _context;
        public OrderRepository(OrderManagementContext orderManagementContext)
        {
            _context = orderManagementContext;
        }

        public async Task<IEnumerable<Order>> GetOrderAsync(CancellationToken cancellationToken)
        {
            return await _context.Orders.ToListAsync(cancellationToken);
        }
        public async Task<Order> GetOrderByIdAsync(int id, CancellationToken cancellationToken)
        {
            return await _context.Orders.FirstOrDefaultAsync(o => o.Id == id, cancellationToken);
        }
        public async Task AddOrderAsync(Order o, CancellationToken cancellationToken)
        {
            await _context.Orders.AddAsync(o, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }
        public async Task UpdateOrderAsync(Order o, CancellationToken cancellationToken)
        {
            var existOrder = await GetOrderByIdAsync(o.Id, cancellationToken);

            if (existOrder != null)
            {
                existOrder.CustomerId = o.CustomerId;

                await _context.SaveChangesAsync(cancellationToken);
            }
        }

        public async Task DeleteOrderAsync(int id, CancellationToken cancellationToken)
        {
            var order = await _context.Orders.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

            if (order != null)
            {
                _context.Orders.Remove(order);
                await _context.SaveChangesAsync(cancellationToken);
            }
        }
    }
}