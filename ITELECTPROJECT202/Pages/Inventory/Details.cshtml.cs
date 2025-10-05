using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ITELECTPROJECT202.Data;
using ITELECTPROJECT202.Models;

namespace ITELECTPROJECT202.Pages.Inventory
{
    public class DetailsModel : PageModel
    {
        private readonly InventoryDbContext _context;

        public DetailsModel(InventoryDbContext context)
        {
            _context = context;
        }

        public InventoryItem InventoryItem { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Retrieves details of a single inventory item.
            InventoryItem = await _context.InventoryItems.FirstOrDefaultAsync(m => m.Id == id);

            if (InventoryItem == null)
            {
                return NotFound();
            }
            return Page();
        }
    }
}