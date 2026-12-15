using OrderManagementSystem.Models;

namespace OrderManagementSystem.Repositiories.Interfaces
{
    public interface IOrderRepository
    {
        Task<IEnumerable<Order>> GetOrdersAsync(CancellationToken cancellationToken);
        Task<Order> GetOrderByIdAsync(int id, CancellationToken cancellationToken);

        Task AddOrderAsync(Order order, CancellationToken cancellationToken);

        Task UpdateOrderAsync(Order order, CancellationToken cancellationToken);

        Task DeleteOrderAsync(int id, CancellationToken cancellationToken);

        Task<decimal> GetTotalAmountAsync(int id, CancellationToken cancellationToken);
    }
}
