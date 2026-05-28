using Home_Sumilation_2.DAL;
using Home_Sumilation_2.Migrations;
using Home_Sumilation_2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Home_Sumilation_2.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            List<Place> places = await _context.Places
                .Include(p => p.City)
                .ToListAsync();
            return View(places);
        }
        public async Task<IActionResult> Details(int? id)
        {  
            if (id is null) return NotFound();
            Place? place = await _context.Places
                 .Include(p => p.City)
                 .FirstOrDefaultAsync(p => p.Id == id);
            if (place is null) return NotFound();
            return View(place);
        }
    }
}
