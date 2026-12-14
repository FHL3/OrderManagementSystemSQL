using System.ComponentModel.DataAnnotations;

namespace OrderManagementSystem.Models
{
    public class Order : SharedProperties
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }
    }
}
