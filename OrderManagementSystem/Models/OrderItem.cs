using System.ComponentModel.DataAnnotations;

namespace OrderManagementSystem.Models
{
    public class OrderItem
    {
        [Key]
        public int Id { get; set; }
        public int Quantity { get; set; }
        public int OrderId { get; set; } //reperesents fk
        public int ProductId { get; set; }

        public Order Orders { get; set; }
        public Product Products { get; set; }
      
    }
}
