
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartRouteCampus.Data;
using SmartRouteCampus.Models;

namespace SmartRouteCampus.Controllers
{
    public class BusRouteController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BusRouteController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Routes.ToListAsync());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BusRoute route)
        {
            if (ModelState.IsValid)
            {
                _context.Routes.Add(route);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(route);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var route = await _context.Routes.FindAsync(id);

            if (route == null) return NotFound();

            return View(route);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, BusRoute route)
        {
            if (id != route.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(route);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(route);
        }

        public async Task<IActionResult> Details(int id)
        {
            var route = await _context.Routes.FindAsync(id);

            if (route == null) return NotFound();

            return View(route);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var route = await _context.Routes.FindAsync(id);

            if (route == null) return NotFound();

            return View(route);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var route = await _context.Routes.FindAsync(id);

            if (route != null)
            {
                _context.Routes.Remove(route);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
