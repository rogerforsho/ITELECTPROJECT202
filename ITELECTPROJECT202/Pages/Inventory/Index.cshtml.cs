using ITELECTPROJECT202.Data;
using ITELECTPROJECT202.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ITELECTPROJECT202.Pages.Inventory
{
    public class IndexModel : PageModel
    {
        private readonly InventoryDbContext _context;

        public IndexModel(InventoryDbContext context)
        {
            _context = context;
        }

        public IList<InventoryItem> InventoryItems { get; set; }

        public async Task OnGetAsync()
        {
            //  Retrieves all inventory items from the database.
            InventoryItems = await _context.InventoryItems.ToListAsync();
        }
    }
}