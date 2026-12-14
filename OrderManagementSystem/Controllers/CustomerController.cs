using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderManagementSystem.Data;
using OrderManagementSystem.Models;
using OrderManagementSystem.Services;

namespace OrderManagementSystem.Controllers
{
    [Route("api/customers")]
    [ApiController]
    public class CustomerController : ControllerBase
    {

        private readonly CustomerService _customerService;
        public CustomerController(CustomerService customerService)
        {
            _customerService = customerService;
        }

        // GET: api/<CustomerController>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Customer>>> GetCustomers(CancellationToken cancellationToken)
        {
            var customers =  await _customerService.GetCustomersAsync(cancellationToken);
            return Ok(customers);
        }

        // GET api/<CustomersController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Customer>> GetCustomer(int id, CancellationToken cancellationToken)
        {
            var customer = await _customerService.GetCustomerByIdAsync(id, cancellationToken);
            if (customer == null)
            {
                return NotFound("Customer Not found");
            }
            return Ok(customer);

        }
        // POST api/<CustomersController>
        [HttpPost]
        public async Task<IActionResult> AddCustomer(Customer customer, CancellationToken cancellationToken)
        {
             await _customerService.AddCustomerAsync(customer, cancellationToken);

            return CreatedAtAction(nameof(Customer), new {id = customer.Id }, customer);
        }

        // PUT api/<CustomersController>/5
        [HttpPut]
        [Route("UpdateCustomer")]
        public async Task<IActionResult> UpdateCustomer(Customer customer, CancellationToken cancellationToken)
        {
            var existingCust = await _customerService.GetCustomerByIdAsync(customer.Id, cancellationToken);

            if (existingCust == null)
            {
                return NotFound("Customer not found");
            }

            await _customerService.UpdateCustomerAsync(customer, cancellationToken);

            return Ok("Customer successfully updated");
        }

        // DELETE api/<CustomersController>/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCustomer(int id, CancellationToken cancellationToken)
        {
            var existingCust = await _customerService.GetCustomerByIdAsync(id, cancellationToken);

            if (existingCust == null)
            {
                return NotFound("Customer not found");
            }

            await _customerService.DeleteCustomerAsync(id, cancellationToken);

            return Ok("Customer successfully deleted");
        }
    }
}
