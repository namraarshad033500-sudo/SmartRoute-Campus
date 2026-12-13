using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SmartRouteCampus.Data;
using SmartRouteCampus.Models;

namespace SmartRouteCampus.Controllers
{
    public class BusAlertController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BusAlertController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: BusAlert
        public async Task<IActionResult> Index()
        {
            var alerts = await _context.BusAlerts
                .Include(a => a.Driver)
                .OrderByDescending(a => a.Id)
                .ToListAsync();

            return View(alerts);
        }

        // GET: BusAlert/Create
        public async Task<IActionResult> Create()
        {
            var drivers = await _context.Drivers.ToListAsync();
            ViewBag.Drivers = new SelectList(drivers, "Id", "Name");
            return View();
        }

        // POST: BusAlert/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BusAlert busAlert)
        {
            // Database NOT NULL constraints se bachne ke liye default values assign ki ja rahi hain
            if (string.IsNullOrEmpty(busAlert.Type))
            {
                busAlert.Type = "General";
            }
            if (string.IsNullOrEmpty(busAlert.AlertType))
            {
                busAlert.AlertType = "General Alert";
            }

            if (ModelState.IsValid)
            {
                _context.Add(busAlert);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Alert sent successfully for the driver!";
                return RedirectToAction(nameof(Index));
            }

            var drivers = await _context.Drivers.ToListAsync();
            ViewBag.Drivers = new SelectList(drivers, "Id", "Name", busAlert.DriverId);
            return View(busAlert);
        }
    }
}