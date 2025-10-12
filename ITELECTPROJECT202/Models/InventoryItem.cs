using System.ComponentModel.DataAnnotations;

namespace ITELECTPROJECT202.Models
{
    /// Represents an item in the inventory system.
    /// This class defines the data structure for storing inventory item information.
    public class InventoryItem
    {
        
        public int Id { get; set; }

       

        [Required]
        [StringLength(255)]
        public string Name { get; set; } = "";

       
       
        [Required]
        [Range(0, int.MaxValue)]
        public int Quantity { get; set; }

        [Required]
        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }

        
        /// This field is optional and can be null.
        public string? Description { get; set; }
    }
}