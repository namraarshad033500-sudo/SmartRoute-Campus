using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SmartRouteCampus.Data;
using SmartRouteCampus.Models;

namespace SmartRouteCampus.Controllers
{
    public class BusDriverController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BusDriverController(ApplicationDbContext context)
        {
            _context = context;
        }

        private async Task LoadBusesAsync(int? selectedBusId = null)
        {
            var buses = await _context.Buses
                .AsNoTracking()
                .OrderBy(b => b.BusNumber)
                .ToListAsync();

            ViewBag.Buses = new SelectList(buses, "Id", "BusNumber", selectedBusId);
        }

        // GET: BusDriver
        public async Task<IActionResult> Index()
        {
            var drivers = await _context.Drivers.ToListAsync();
            return View(drivers);
        }

        // GET: BusDriver/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var busDriver = await _context.Drivers
                .FirstOrDefaultAsync(m => m.Id == id);

            if (busDriver == null) return NotFound();

            return View(busDriver);
        }

        // GET: BusDriver/Create
        public async Task<IActionResult> Create()
        {
            await LoadBusesAsync();
            return View();
        }

        // POST: BusDriver/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BusDriver busDriver)
        {
            if (ModelState.IsValid)
            {
                _context.Add(busDriver);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Driver added successfully!";
                return RedirectToAction(nameof(Index));
            }
            await LoadBusesAsync(busDriver.BusId);
            return View(busDriver);
        }

        // GET: BusDriver/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var busDriver = await _context.Drivers.FindAsync(id);
            if (busDriver == null) return NotFound();

            await LoadBusesAsync(busDriver.BusId);
            return View(busDriver);
        }

        // POST: BusDriver/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, BusDriver busDriver)
        {
            if (id != busDriver.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(busDriver);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Driver updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Drivers.Any(e => e.Id == busDriver.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            await LoadBusesAsync(busDriver.BusId);
            return View(busDriver);
        }

        // GET: BusDriver/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var busDriver = await _context.Drivers
                .FirstOrDefaultAsync(m => m.Id == id);

            if (busDriver == null) return NotFound();

            return View(busDriver);
        }

        // POST: BusDriver/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var busDriver = await _context.Drivers.FindAsync(id);
            if (busDriver != null)
            {
                _context.Drivers.Remove(busDriver);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Driver deleted successfully!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}