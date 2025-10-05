using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ITELECTPROJECT202.Data;
using ITELECTPROJECT202.Models;

namespace ITELECTPROJECT202.Pages.Inventory
{
   
    /// PageModel for handling inventory item editing operations.
    /// Implements transactional database operations for data consistency.
  
    public class EditModel : PageModel
    {
        private readonly InventoryDbContext _context;

        
        /// Initializes a new instance of the EditModel.
        
        /// <param name="context">The database context for inventory operations.</param>
        public EditModel(InventoryDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public InventoryItem InventoryItem { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            InventoryItem = await _context.InventoryItems.FirstOrDefaultAsync(m => m.Id == id);

            if (InventoryItem == null)
            {
                return NotFound();
            }
            return Page();
        }

        
        /// Handles POST requests to update an inventory item with transaction support.
        /// 
        /// Transaction Flow:
        /// 1. Begins a database transaction
        /// 2. Attempts to update the inventory item
        /// 3. Commits the transaction if successful
        /// 4. Rolls back if any error occurs
        /// 
        /// Concurrency handling:
        /// - Checks for concurrent updates using EF Core's concurrency tokens
        /// - Rolls back transaction if concurrency conflict is detected
        /// 
        /// Error Handling:
        /// - Automatically rolls back on any exception
        /// - Handles DbUpdateConcurrencyException separately for concurrency conflicts
        /// </summary>
        /// <returns>
        /// - RedirectToPage("./Index") on successful update
        /// - Page() if model validation fails
        /// - NotFound() if item no longer exists
        /// </returns>
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Begin transaction for data consistency
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Mark entity as modified and attempt to save changes
                _context.Attach(InventoryItem).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                
                // Commit transaction if all operations successful
                await transaction.CommitAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // Roll back transaction on concurrency conflict
                await transaction.RollbackAsync();
                if (!InventoryItemExists(InventoryItem.Id))
                {
                    return NotFound();
                }
                throw;
            }
            catch (Exception)
            {
                // Roll back transaction on any other error
                await transaction.RollbackAsync();
                throw;
            }

            return RedirectToPage("./Index");
        }

        private bool InventoryItemExists(int id)
        {
            return _context.InventoryItems.Any(e => e.Id == id);
        }
    }
}