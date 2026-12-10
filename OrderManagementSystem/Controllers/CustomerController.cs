using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderManagementSystem.Data;
using OrderManagementSystem.Models;

namespace OrderManagementSystem.Controllers
{
    [Route("api/customers")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly OrderManagementContext _context;

        public CustomerController(OrderManagementContext context)
        {
            _context = context;
        }

        // GET: api/<CustomerController>
        [HttpGet]
        public async Task<IEnumerable<Customer>> GetCustomers()
        {
            return await _context.Customers.ToListAsync();
        }

        // GET api/<CustomersController>/5
        [HttpGet("{id}")]
        public async Task<Customer> GetCustomer(int id)
        {
            return await _context.Customers.FindAsync(id);

        }
        // POST api/<CustomersController>
        [HttpPost]
        public async Task AddCustomer(Customer customer)
        {
            
            _context.Customers.Add(customer);

            await _context.SaveChangesAsync();
            
        }

        // PUT api/<CustomersController>/5
        [HttpPut("{id}")]
        [Route("UpdateCustomer")]
        public async Task UpdateCustomer(int id, Customer customer)
        {
            if (id == customer.Id)
            {
                _context.Entry(customer).State = EntityState.Modified;

                await _context.SaveChangesAsync();
            }

        }

        // DELETE api/<CustomersController>/5
        [HttpDelete("{id}")]
        public async Task<string> DeleteCustomer(int id)
        {
            var cust = await _context.Customers.Where(c => c.Id == id).FirstOrDefaultAsync();

            if (cust != null)
            {
                _context.Customers.Remove(cust);
                await _context.SaveChangesAsync();
                return "Customer deleted successfully";
            }
            else
            {
                return "Customer not found.";
            }
        }
    }
}
