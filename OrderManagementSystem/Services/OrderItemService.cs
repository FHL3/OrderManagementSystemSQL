using Microsoft.AspNetCore.Http.HttpResults;
using OrderManagementSystem.Models;
using OrderManagementSystem.Repositiories;
using OrderManagementSystem.Repositiories.Interfaces;
using OrderManagementSystem.Services.Interfaces;

namespace OrderManagementSystem.Services
{
    public class OrderItemService : IOrderItemService
    {
        private readonly IOrderItemRepository _orderItemRepository;
        public OrderItemService(IOrderItemRepository orderItemRepository)
        {
            _orderItemRepository = orderItemRepository;
        }
        public async Task<IEnumerable<OrderItem>> GetOrderItemAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var orderitems = await _orderItemRepository.GetOrderItemsAsync(cancellationToken);
                if (orderitems.Any())
                {
                    return orderitems;
                }
                return new List<OrderItem>();
            }
            catch (Exception ex)
            {
                throw new Exception($"Class: {nameof(OrderItemService)} Method: {nameof(GetOrderItemAsync)} Message: {ex.Message}");
            }
        }

        public async Task<OrderItem> GetOrderItemByIdAsync(int id, CancellationToken cancellationToken)
        {
            try
            {
                var orderItem = await _orderItemRepository.GetOrderItemByIdAsync(id, cancellationToken);
                if (orderItem != null)
                {
                    return orderItem;
                }
                return null;

            }
            catch (Exception ex)
            {
                throw new Exception($"Class: {nameof(OrderItemService)} Method: {nameof(GetOrderItemAsync)} Message: {ex.Message}", ex);
            }
        }
        public async Task AddOrderItemAsync(OrderItem orderItem, CancellationToken cancellationToken)
        {
            try
            {
                await _orderItemRepository.AddOrderItemAsync(orderItem, cancellationToken);
            }
            catch (Exception ex)
            {

                throw new Exception($"Class: {nameof(OrderItemService)} Method: {nameof(AddOrderItemAsync)} Message: {ex.Message}");
            }
        }
        public async Task UpdateOrderItemAsync(OrderItem orderItem, CancellationToken cancellationToken)
        {
            try
            {
                await _orderItemRepository.UpdateOrderItemAsync(orderItem, cancellationToken);
            }
            catch (Exception ex)
            {

                throw new Exception($"Class: {nameof(OrderItemService)} Method: {nameof(UpdateOrderItemAsync)} Message: {ex.Message}");
            }
        }
        public async Task DeleteOrderItemAsync(int id, CancellationToken cancellationToken)
        {
            try
            {
                await _orderItemRepository.DeleteOrderItemAsync(id, cancellationToken);
            }
            catch (Exception ex)
            {

                throw new Exception($"Class: {nameof(OrderItemService)} Method: {nameof(DeleteOrderItemAsync)} Message: {ex.Message}");
            }
        }

    }
}
