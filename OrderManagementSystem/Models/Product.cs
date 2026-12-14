using System.ComponentModel.DataAnnotations;

namespace OrderManagementSystem.Models
{
    public class Product : SharedProperties
    {
        public int Id { get; set; }
        public string Name { get; set; }

    }
}
