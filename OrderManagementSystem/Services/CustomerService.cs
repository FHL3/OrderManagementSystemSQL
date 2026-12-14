using OrderManagementSystem.Models;
using OrderManagementSystem.Repositiories.Interfaces;
using OrderManagementSystem.Services.Interfaces;

namespace OrderManagementSystem.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;
        public CustomerService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<IEnumerable<Customer>> GetCustomersAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var customers = await _customerRepository.GetCustomersAsync(cancellationToken);
                if (customers.Any())
                {
                    return customers;
                }
                return new List<Customer>();
            }
            catch (Exception ex)
            {
                throw new Exception($"Class: {nameof(CustomerService)} Method: {nameof(GetCustomersAsync)} Message: {ex.Message}");
            }
        }

        public async Task<Customer> GetCustomerByIdAsync(int id, CancellationToken cancellationToken)
        {
            try
            {
                var customer = await _customerRepository.GetCustomerByIdAsync(id, cancellationToken);
                if (customer != null)
                {
                    return customer;
                }
                return null;

            } catch (Exception ex)
            {
                throw new Exception($"Class: {nameof(CustomerService)} Method: {nameof(GetCustomerByIdAsync)} Message: {ex.Message}", ex);
            }
        }
        public async Task AddCustomerAsync(Customer customer, CancellationToken cancellationToken)
        {
            try
            {
                await _customerRepository.AddCustomerAsync(customer, cancellationToken);
            }
            catch (Exception ex)
            {

                throw new Exception($"Class: {nameof(CustomerService)} Method: {nameof(AddCustomerAsync)} Message: {ex.Message}");
            }
        }
        public async Task UpdateCustomerAsync(Customer customer, CancellationToken cancellationToken)
        {
            try
            {
                await _customerRepository.UpdateCustomerAsync(customer, cancellationToken);
            }
            catch (Exception ex)
            {

                throw new Exception($"Class: {nameof(CustomerService)} Method: {nameof(UpdateCustomerAsync)} Message: {ex.Message}");
            }
        }
        public async Task DeleteCustomerAsync(int id, CancellationToken cancellationToken)
        {
            try
            {
                await _customerRepository.DeleteCustomerAsync(id, cancellationToken);
            }
            catch (Exception ex)
            {

                throw new Exception($"Class: {nameof(CustomerService)} Method: {nameof(DeleteCustomerAsync)} Message: {ex.Message}");
            }
        }
    }
}
