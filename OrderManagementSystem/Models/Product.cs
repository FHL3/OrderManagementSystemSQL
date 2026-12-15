using System.ComponentModel.DataAnnotations;

namespace OrderManagementSystem.Models
{
    public class Product : SharedProperties
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity {  get; set; }
        public bool IsAvailable { get; set; } = true;

    }
}
