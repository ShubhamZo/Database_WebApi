using System.ComponentModel.DataAnnotations;

namespace MyApp.Models.Entities
{
    public class Product
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
       
        public decimal Price { get; set; }
        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;


    }
}
