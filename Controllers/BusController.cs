using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SmartRouteCampus.Data;
using SmartRouteCampus.Models;

namespace SmartRouteCampus.Controllers
{
    public class BusController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BusController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Load routes for dropdown
        private async Task LoadRoutesAsync(int? selectedRouteId = null)
        {
            var routes = await _context.Routes
                .AsNoTracking()
                .OrderBy(r => r.RouteName)
                .ToListAsync();

            ViewBag.Routes = new SelectList(
                routes,
                "Id",
                "RouteName",
                selectedRouteId
            );
        }

        // GET: Bus
        public async Task<IActionResult> Index()
        {
            var buses = await _context.Buses
                .Include(b => b.AssignedRoute)
                .ToListAsync();

            return View(buses);
        }

        // GET: Bus/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var bus = await _context.Buses
                .Include(b => b.AssignedRoute)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (bus == null)
                return NotFound();

            return View(bus);
        }

        // GET: Bus/Create
        public async Task<IActionResult> Create()
        {
            await LoadRoutesAsync();
            return View();
        }

        // POST: Bus/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Bus bus)
        {
            if (bus.RouteId == null)
            {
                ModelState.AddModelError(
                    "RouteId",
                    "Please select an assigned route."
                );
            }
            else if (!await _context.Routes.AnyAsync(
                r => r.Id == bus.RouteId))
            {
                ModelState.AddModelError(
                    "RouteId",
                    "Selected route does not exist."
                );
            }

            if (ModelState.IsValid)
            {
                _context.Buses.Add(bus);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            await LoadRoutesAsync(bus.RouteId);
            return View(bus);
        }

        // GET: Bus/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var bus = await _context.Buses.FindAsync(id);

            if (bus == null)
                return NotFound();

            await LoadRoutesAsync(bus.RouteId);
            return View(bus);
        }

        // POST: Bus/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Bus bus)
        {
            if (id != bus.Id)
                return NotFound();

            if (bus.RouteId == null)
            {
                ModelState.AddModelError(
                    "RouteId",
                    "Please select an assigned route."
                );
            }
            else if (!await _context.Routes.AnyAsync(
                r => r.Id == bus.RouteId))
            {
                ModelState.AddModelError(
                    "RouteId",
                    "Selected route does not exist."
                );
            }

            if (ModelState.IsValid)
            {
                var existingBus = await _context.Buses
                    .FirstOrDefaultAsync(b => b.Id == id);

                if (existingBus == null)
                    return NotFound();

                existingBus.BusNumber = bus.BusNumber;
                existingBus.RouteId = bus.RouteId;
                existingBus.Capacity = bus.Capacity;
                existingBus.Latitude = bus.Latitude;
                existingBus.Longitude = bus.Longitude;
                existingBus.IsActive = bus.IsActive;

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            await LoadRoutesAsync(bus.RouteId);
            return View(bus);
        }

        // GET: Bus/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var bus = await _context.Buses
                .Include(b => b.AssignedRoute)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (bus == null)
                return NotFound();

            return View(bus);
        }

        // POST: Bus/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var bus = await _context.Buses.FindAsync(id);

            if (bus != null)
            {
                _context.Buses.Remove(bus);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // Toggle Active / Inactive Status (Syncs with Live Tracking)
        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var bus = await _context.Buses.FindAsync(id);
            if (bus != null)
            {
                bus.IsActive = !bus.IsActive;
                _context.Update(bus);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}