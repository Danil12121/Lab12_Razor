using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TaxiPark.Data;
using TaxiPark.Models;

namespace TaxiPark.pages
{
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DetailsModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public Driver Driver { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            var driver = await _context.Drivers.FirstOrDefaultAsync(m => m.Id == id);
            if (driver == null) return NotFound();
            
            Driver = driver;
            return Page();
        }
    }
}