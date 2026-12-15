using OrderManagementSystem.Models;

namespace OrderManagementSystem.Repositiories.Interfaces
{
    public interface IOrderItemRepository
    {
        Task<IEnumerable<OrderItem>> GetOrderItemsAsync(CancellationToken cancellationToken);
        Task<OrderItem> GetOrderItemByIdAsync(int id, CancellationToken cancellationToken);

        Task AddOrderItemAsync(OrderItem orderItem, CancellationToken cancellationToken);

        Task UpdateOrderItemAsync(OrderItem orderitem, CancellationToken cancellationToken);

        Task DeleteOrderItemAsync(int id, CancellationToken cancellationToken);
    }
}
