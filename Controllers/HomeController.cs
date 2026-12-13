using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartRouteCampus.Data;
using SmartRouteCampus.Models;
using System.Diagnostics;

namespace SmartRouteCampus.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<HomeController> _logger;

        public HomeController(ApplicationDbContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            // Direct 8 fleet fixed kar dein taake 2 ki bajaye 8 show ho
            int totalFleet = 8;

            // Database se active buses count karein (agar database mein hain)
            int activeBuses = await _context.Buses.CountAsync(b => b.IsActive);

            // Agar database khali hai ya active buses 0 hain, toh default 2 active maan lein ya apni marzi ka rakhein
            if (activeBuses == 0)
            {
                activeBuses = 2;
            }

            int inactiveBuses = totalFleet - activeBuses;

            ViewBag.TotalFleet = totalFleet;
            ViewBag.ActiveBuses = activeBuses;
            ViewBag.InactiveBuses = inactiveBuses;
            ViewBag.TotalRoutes = 8; // Total routes

            // Database se recent Live System Alerts fetch karna
            var recentAlerts = await _context.BusAlerts
                .Include(a => a.Driver)
                .OrderByDescending(a => a.Id)
                .Take(5)
                .ToListAsync();

            return View(recentAlerts);
        }

        [HttpGet]
        public IActionResult SyncBusStatus()
        {
            return Json(new
            {
                eta = "7 Minutes",
                gps = "33.6445, 73.0425 (Updated just now)",
                lastSynced = DateTime.Now.ToString("hh:mm:ss tt")
            });
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
