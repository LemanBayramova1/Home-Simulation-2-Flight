using Home_Sumilation_2.Areas.Admin.ViewModels.Place;
using Home_Sumilation_2.DAL;
using Home_Sumilation_2.Models;
using Home_Sumilation_2.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Home_Sumilation_2.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class PlaceController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public PlaceController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            List<Place> places = await _context.Places
                .Include(p => p.City)
                .ToListAsync();
            return View(places);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.City = await _context.Cities.ToListAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreatePlaceVm placeVM)
        {
            ViewBag.City = await _context.Cities.ToListAsync();

            if (placeVM.ImageFile is null)
            {
                ModelState.AddModelError("ImageFile", "ImageFile is required");
                return View(placeVM);
            }
            else
            {
                if (!placeVM.ImageFile.ContentType.Contains("image/"))
                {
                    ModelState.AddModelError("ImageFile", "ImageFile must be an image");
                    return View(placeVM);
                }
                if (placeVM.ImageFile.Length > 2 * 1024 * 1024)
                {
                    ModelState.AddModelError("ImageFile", "ImageFile size must be 2MB");
                    return View(placeVM);
                }
            }
            if (!ModelState.IsValid)
            {
                return View(placeVM);
            }

            Place place = new Place
            {
                Name = placeVM.Name,
                FullAdress = placeVM.FullAddress,
                CityId = placeVM.CityId,
                ImageUrl = placeVM.ImageFile.SaveImage(_env, "uploads/places")
            };
            await _context.Places.AddAsync(place);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            Place place = await _context.Places.FindAsync(id);
            if (place == null) return NotFound();
            place.IsDeleted = true;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        public async Task<IActionResult> Restore(int? id)
        {
            if (id == null) return NotFound();
            Place place = await _context.Places.FindAsync(id);
            if (place == null) return NotFound();
            place.IsDeleted = false;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(int? id)
        {
            ViewBag.City = await _context.Cities.ToListAsync();

            if (id is null) return NotFound();

            Place place = await _context.Places
                .Include(p => p.City)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (place == null) return NotFound();

            UpdatePlaceVm placeVM = new UpdatePlaceVm
            {
                Name = place.Name,
                FullAddress = place.FullAdress,
                CityId = place.CityId,
                ImageURL = place.ImageUrl,
            };

            return View(placeVM);
        }
        [HttpPost]
        public async Task<IActionResult> Update(UpdatePlaceVm placeVM)
        {
            ViewBag.City = await _context.Cities.ToListAsync();

            if (!ModelState.IsValid)
            {
                return View(placeVM);
            }

            Place place = await _context.Places
                .Include(p => p.City)
                .FirstOrDefaultAsync(p => p.Id == placeVM.Id);

            if (place == null) return NotFound(); place.Name = placeVM.Name;
            place.FullAdress = placeVM.FullAddress;
            place.CityId = placeVM.CityId;
            if (placeVM.ImageFile is not null)
            {
                place.ImageUrl = placeVM.ImageFile.SaveImage(_env, "uploads/employee");
            }
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
