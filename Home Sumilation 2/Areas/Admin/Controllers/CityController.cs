using Home_Sumilation_2.Areas.Admin.ViewModels.City;
using Home_Sumilation_2.DAL;
using Home_Sumilation_2.Migrations;
using Home_Sumilation_2.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Home_Sumilation_2.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class CityController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public CityController(AppDbContext db, IWebHostEnvironment env)
        {
            _context = db;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            List<City> cities = await _context.Cities.ToListAsync();
            return View(cities);
        }
        public async Task<IActionResult> Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateCityVm cityVM)
        {
            if (!ModelState.IsValid) return View(cityVM);
            City city = new City
            {
                Name = cityVM.Name,
            };
            await _context.Cities.AddAsync(city);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            City city = await _context.Cities.FindAsync(id);
            if (city == null) return NotFound();
            city.IsDeleted = true;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Restore(int? id)
        {
            if (id == null) return NotFound();
            City city = await _context.Cities.FindAsync(id);
            if (city == null) return NotFound();
            city.IsDeleted = false;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Update(int? id)
        {  if (id is null) return NotFound();
            City city = await _context.Cities.FindAsync(id);
            if (city == null) return NotFound();
            UpdateCityVm cityVM = new UpdateCityVm
            {
                Name = city.Name,
            };
            return View(cityVM);
        }

        [HttpPost]
        public async Task<IActionResult> Update(UpdateCityVm cityVM)
        {  if (!ModelState.IsValid)
            {
                return View(cityVM);
            }
            City city = await _context.Cities.FindAsync(cityVM.Id);
            if (city == null) return NotFound();
            city.Name = cityVM.Name;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}

