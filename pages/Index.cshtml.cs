using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TaxiPark.Data;
using TaxiPark.Models;

namespace TaxiPark.pages
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(TaxiPark.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Driver> Drivers { get; set; } = default!;

        public async Task OnGetAsync()
        {
            Drivers = await _context.Drivers.ToListAsync();
        }
    }
}