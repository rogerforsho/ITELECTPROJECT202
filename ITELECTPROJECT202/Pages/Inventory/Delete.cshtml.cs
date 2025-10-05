using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ITELECTPROJECT202.Data;
using ITELECTPROJECT202.Models;

namespace ITELECTPROJECT202.Pages.Inventory
{
    public class DeleteModel : PageModel
    {
        private readonly InventoryDbContext _context;

        public DeleteModel(InventoryDbContext context)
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

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            //  Deletes an inventory item transactionally.
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                InventoryItem = await _context.InventoryItems.FindAsync(id);
                if (InventoryItem != null)
                {
                    _context.InventoryItems.Remove(InventoryItem);
                    await _context.SaveChangesAsync();
                }
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }

            return RedirectToPage("./Index");
        }
    }
}