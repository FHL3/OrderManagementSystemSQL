using System.ComponentModel.DataAnnotations;

namespace OrderManagementSystem.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public Customer Customers { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; }
    }
}
