using OrderManagementSystem.Models;
using OrderManagementSystem.Repositiories;
using OrderManagementSystem.Repositiories.Interfaces;
using OrderManagementSystem.Services.Interfaces;

namespace OrderManagementSystem.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRespository;
        public OrderService(IOrderRepository orderRespository)
        {
            _orderRespository = orderRespository;
        }
        public async Task<IEnumerable<Order>> GetOrdersAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var orders = await _orderRespository.GetOrdersAsync(cancellationToken);
                if (orders.Any())
                {
                    return orders;
                }
                return new List<Order>();
            }
            catch (Exception ex)
            {
                throw new Exception($"Class: {nameof(OrderService)} Method: {nameof(GetOrdersAsync)} Message: {ex.Message}");
            }
        }

        public async Task<Order> GetOrderByIdAsync(int id, CancellationToken cancellationToken)
        {
            try
            {
                var order = await _orderRespository.GetOrderByIdAsync(id, cancellationToken);
                if (order != null)
                {
                    return order;
                }
                return null;

            }
            catch (Exception ex)
            {
                throw new Exception($"Class: {nameof(OrderService)} Method: {nameof(GetOrderByIdAsync)} Message: {ex.Message}", ex);
            }
        }
        public async Task AddOrderAsync(Order order, CancellationToken cancellationToken)
        {
            try
            {
                await _orderRespository.AddOrderAsync(order, cancellationToken);
            }
            catch (Exception ex)
            {

                throw new Exception($"Class: {nameof(OrderService)} Method: {nameof(AddOrderAsync)} Message: {ex.Message}");
            }
        }
        public async Task UpdateOrderAsync(Order order, CancellationToken cancellationToken)
        {
            try
            {
                await _orderRespository.UpdateOrderAsync(order, cancellationToken);
            }
            catch (Exception ex)
            {

                throw new Exception($"Class: {nameof(OrderService)} Method: {nameof(UpdateOrderAsync)} Message: {ex.Message}");
            }
        }
        public async Task DeleteOrderAsync(int id, CancellationToken cancellationToken)
        {
            try
            {
                await _orderRespository.DeleteOrderAsync(id, cancellationToken);
            }
            catch (Exception ex)
            {

                throw new Exception($"Class: {nameof(CustomerService)} Method: {nameof(DeleteOrderAsync)} Message: {ex.Message}");
            }
        }
        public async Task<decimal> GetTotalAsync(int id, CancellationToken cancellationToken)
        {
            return await _orderRespository.GetTotalAmountAsync(id , cancellationToken);
        }
    }
}