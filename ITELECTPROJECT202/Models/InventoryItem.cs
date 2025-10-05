using System.ComponentModel.DataAnnotations;

namespace ITELECTPROJECT202.Models
{
    /// Represents an item in the inventory system.
    /// This class defines the data structure for storing inventory item information.
    public class InventoryItem
    {
        
        /// Gets or sets the unique identifier for the inventory item.
        /// This is the primary key in the database.
        public int Id { get; set; }

       
        /// Gets or sets the name of the inventory item.
        /// This field is required and has a maximum length of 255 characters.
        [Required]
        [StringLength(255)]
        public string Name { get; set; } = "";

       
        /// Gets or sets the quantity of the item in inventory.
        /// This field is required and must be a non-negative number.
       
        [Required]
        [Range(0, int.MaxValue)]
        public int Quantity { get; set; }

        /// Gets or sets the price of the item.
        /// This field is required and must be a non-negative decimal number.
        [Required]
        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }

        /// Gets or sets the description of the item.
        /// This field is optional and can be null.
        public string? Description { get; set; }
    }
}