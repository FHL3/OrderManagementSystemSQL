using System.ComponentModel.DataAnnotations;

namespace OrderManagementSystem.Models
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int Quantity { get; set; }
        public int OrderId { get; set; } 
        public int ProductId { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }

        public Order Orders { get; set; }
        public Product Products { get; set; }
      
    }
}
