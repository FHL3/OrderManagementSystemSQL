using OrderManagementSystem.Models;

namespace OrderManagementSystem.Services.Interfaces
{
    public interface IOrderItemService
    {
        Task<IEnumerable<OrderItem>> GetOrderItemAsync(CancellationToken cancellationToken);

        Task<OrderItem?> GetOrderItemByIdAsync(int id, CancellationToken cancellationToken);

        Task AddOrderItemAsync(OrderItem orderItem, CancellationToken cancellationToken);

        Task UpdateOrderItemAsync(OrderItem orderItem, CancellationToken cancellationToken);

        Task DeleteOrderItemAsync(int id, CancellationToken cancellationToken);
    }
}
