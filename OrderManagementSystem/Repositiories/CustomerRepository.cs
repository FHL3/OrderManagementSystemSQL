using Microsoft.EntityFrameworkCore;
using OrderManagementSystem.Data;
using OrderManagementSystem.Models;
using OrderManagementSystem.Repositiories.Interfaces;

namespace OrderManagementSystem.Repositiories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly OrderManagementContext _context;
        public CustomerRepository(OrderManagementContext context)
        {
            _context = context;
        }
        
        public async Task<IEnumerable<Customer>> GetCustomersAsync(CancellationToken cancellationToken)
        {
            return await _context.Customers.AsNoTracking().ToListAsync(cancellationToken);
        }
        
        public async Task<Customer> GetCustomerByIdAsync(int id, CancellationToken cancellationToken)
        {
            return await _context.Customers.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        }
        public async Task AddCustomerAsync(Customer customer, CancellationToken cancellationToken)
        {
            await _context.Customers.AddAsync(customer,cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }
        public async Task UpdateCustomerAsync(Customer customer, CancellationToken cancellationToken)
        {
            var existCust = await GetCustomerByIdAsync(customer.Id, cancellationToken);

            if (existCust != null)
            {
                existCust.Name = customer.Name;
                existCust.Surname = customer.Surname;
                existCust.PhoneNumber = customer.PhoneNumber;
                existCust.Email = customer.Email;

                await _context.SaveChangesAsync(cancellationToken);
            }
        }

        public async Task DeleteCustomerAsync(int id, CancellationToken cancellationToken)
        {
            var customer = await _context.Customers.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

            if (customer != null)
            {
                _context.Customers.Remove(customer);
                await _context.SaveChangesAsync(cancellationToken);
            }
        }
    }
}
