using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ITELECTPROJECT202.Data;
using ITELECTPROJECT202.Models;

namespace ITELECTPROJECT202.Pages.Inventory
{
    public class CreateModel : PageModel
    {
        private readonly InventoryDbContext _context;

        /// Initializes a new instance of the <see cref="CreateModel"/> class.
   
        /// <param name="context">The database context used to interact with the Inventory database.</param>
        public CreateModel(InventoryDbContext context)
        {
            _context = context;
        }

        
        /// Gets or sets the inventory item that will be created.
        /// This property is bound to the form input on the Razor Page.
       
        [BindProperty]
        public InventoryItem InventoryItem { get; set; } = new();

       
        /// Handles GET requests to the Create page.
        /// Simply returns the page so the user can input a new inventory item.
       
        
        public IActionResult OnGet()
        {
            return Page();
        }

        
        /// **Database Transaction:**
        /// - Adds a new <see cref="InventoryItem"/> to the <c>InventoryItems</c> table.
     
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                // Begin database transaction: add the new item
                _context.InventoryItems.Add(InventoryItem);

                // Commit transaction to the database
                await _context.SaveChangesAsync();

                // Redirect to the Index page after successful save
                return RedirectToPage("./Index");
            }
            catch (Exception)
            {
                // Rollback behavior: error is caught, no transaction is committed
                ModelState.AddModelError(string.Empty, "An error occurred while saving the item. Please try again.");
                return Page();
            }
        }
    }
}
