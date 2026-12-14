using OrderManagementSystem.Models;

namespace OrderManagementSystem.Services.Interfaces
{
        public interface ICustomerService
        {
            Task<IEnumerable<Customer>> GetCustomersAsync(CancellationToken cancellationToken);

            Task<Customer?> GetCustomerByIdAsync(int id, CancellationToken cancellationToken);

            Task AddCustomerAsync(Customer customer, CancellationToken cancellationToken);

            Task UpdateCustomerAsync(Customer customer, CancellationToken cancellationToken);

            Task DeleteCustomerAsync(int id, CancellationToken cancellationToken);
        }
   
}
