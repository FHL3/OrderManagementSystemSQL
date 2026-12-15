using System.ComponentModel.DataAnnotations;

namespace OrderManagementSystem.Models
{
    public class Order : SharedProperties
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public int StatusId { get; set; }
        public decimal TotalAmount { get; set; }
        public Customer Customer { get; set; }
        public Status Status { get; set; }
    }
}
