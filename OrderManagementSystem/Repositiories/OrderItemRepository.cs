using Microsoft.EntityFrameworkCore;
using OrderManagementSystem.Data;
using OrderManagementSystem.Models;
using OrderManagementSystem.Repositiories.Interfaces;

namespace OrderManagementSystem.Repositiories
{
    public class OrderItemRepository : IOrderItemRepository
    {
        private readonly OrderManagementContext _context;
        public OrderItemRepository(OrderManagementContext orderManagementContext)
        {
            _context = orderManagementContext;
        }

        public async Task<IEnumerable<OrderItem>> GetOrderItemsAsync(CancellationToken cancellationToken)
        {
            return await _context.OrderItems.ToListAsync(cancellationToken);
        }
        public async Task<OrderItem> GetOrderItemByIdAsync(int id, CancellationToken cancellationToken)
        {
            return await _context.OrderItems.FirstOrDefaultAsync(o => o.Id == id, cancellationToken);
        }
        public async Task AddOrderItemAsync(OrderItem oi, CancellationToken cancellationToken)
        {
            await _context.OrderItems.AddAsync(oi, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }
        public async Task UpdateOrderItemAsync(OrderItem oi, CancellationToken cancellationToken)
        {
            var existOrder = await GetOrderItemByIdAsync(oi.Id, cancellationToken);

            if (existOrder != null)
            {
                existOrder.OrderId = oi.OrderId;
                existOrder.ProductId = oi.ProductId;
                existOrder.Quantity = oi.Quantity;
                existOrder.UnitPrice = oi.UnitPrice;
                existOrder.LineTotal = oi.LineTotal;

                await _context.SaveChangesAsync(cancellationToken);
            }
        }

        public async Task DeleteOrderItemAsync(int id, CancellationToken cancellationToken)
        {
            var orderItem = await _context.OrderItems.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

            if (orderItem != null)
            {
                _context.OrderItems.Remove(orderItem);
                await _context.SaveChangesAsync(cancellationToken);
            }
        }
        public async Task<decimal> GetOrderItemsTotalAsync(int id, CancellationToken cancellationToken)
        {
            return await _context.OrderItems.Where(i => i.Id == id).SumAsync(i => i.LineTotal, cancellationToken);
        }
    }
}

