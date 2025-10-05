using Microsoft.EntityFrameworkCore;
using ITELECTPROJECT202.Models;

namespace ITELECTPROJECT202.Data
{
    // DB context para sa system Inventory
    //  This context handles the connection and data operations for inventory-related entities.
    public class InventoryDbContext : DbContext
    {
       
        // Initializes a new instance of the InventoryDbContext with the specified options.
        /// <param name="options">The options for configuring the database co   ntext.</param>
        public InventoryDbContext(DbContextOptions<InventoryDbContext> options) : base(options) { }

       
        /// Gets or sets the DbSet of InventoryItems.
        /// This property provides access to inventory items in the database.
     
        public DbSet<InventoryItem> InventoryItems { get; set; }

        /// Configures the model relationships and table mappings.
        /// This method is called when the model is being built.
        /// <param name="modelBuilder">The builder being used to construct the model.</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<InventoryItem>().ToTable("InventoryItems");
        }
    }
}