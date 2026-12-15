using OrderManagementSystem.Models;

namespace OrderManagementSystem.Services.Interfaces
{
    public interface IOrderService
    {
        Task<IEnumerable<Order>> GetOrdersAsync(CancellationToken cancellationToken);

        Task<Order?> GetOrderByIdAsync(int id, CancellationToken cancellationToken);

        Task AddOrderAsync(Order order, CancellationToken cancellationToken);

        Task UpdateOrderAsync(Order order, CancellationToken cancellationToken);

        Task DeleteOrderAsync(int id, CancellationToken cancellationToken);
    }
}
