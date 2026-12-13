using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartRouteCampus.Data;

namespace SmartRouteCampus.Controllers
{
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudentController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var bus = await _context.Buses
                .FirstOrDefaultAsync(b => b.IsActive);

            if (bus == null)
            {
                ViewBag.HasRecord = false;
                ViewBag.ETA = "No active bus";
                ViewBag.CurrentLocation = "Waiting for bus assignment...";
                return View();
            }

            var driver = await _context.Drivers
                .FirstOrDefaultAsync(d => d.AssignedBusNumber == bus.BusNumber);

            ViewBag.HasRecord = true;
            ViewBag.AssignedBus = bus.BusNumber;
            ViewBag.DriverName = driver?.Name ?? "Not assigned";
            ViewBag.DriverPhone = driver?.PhoneNo ?? "Not available";
            ViewBag.ETA = "8 Minutes";
            ViewBag.CurrentLocation = $"{bus.Latitude}, {bus.Longitude}";

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> SyncBusStatus()
        {
            var bus = await _context.Buses.FirstOrDefaultAsync(b => b.IsActive);
            var driver = bus == null ? null :
                await _context.Drivers.FirstOrDefaultAsync(d => d.AssignedBusNumber == bus.BusNumber);

            return Json(new
            {
                hasRecord = bus != null,
                assignedBus = bus?.BusNumber ?? "",
                driverName = driver?.Name ?? "Not assigned",
                driverPhone = driver?.PhoneNo ?? "Not available",
                eta = bus != null ? "8 Minutes" : "No active bus",
                gps = bus != null ? $"{bus.Latitude}, {bus.Longitude}" : "Waiting for bus assignment...",
                lastSynced = DateTime.Now.ToString("hh:mm:ss tt")
            });
        }
    }
}
