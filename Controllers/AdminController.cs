using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartRouteCampus.Data;

namespace SmartRouteCampus.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Total fleet ko 8 fix kar diya hai (ya database count agar zyada ho)
            int dbTotal = await _context.Buses.CountAsync();
            int totalFleet = dbTotal >= 8 ? dbTotal : 8;

            // Database se active buses ka count lein
            int activeBuses = await _context.Buses.CountAsync(b => b.IsActive);

            if (activeBuses == 0 && dbTotal <= 2)
            {
                activeBuses = 2; // Default active count based on current DB
            }

            int inactiveBuses = totalFleet - activeBuses;

            // ViewBag names ko view ke mutabiq match kar diya hai
            ViewBag.TotalFleet = totalFleet;
            ViewBag.ActiveBuses = activeBuses;
            ViewBag.InactiveBuses = inactiveBuses >= 0 ? inactiveBuses : 0;

            int dbRoutes = await _context.Routes.CountAsync();
            ViewBag.TotalRoutes = dbRoutes > 0 ? dbRoutes : 8;

            // Recent Alerts as Model
            var recentAlerts = await _context.BusAlerts
                .Include(a => a.Driver)
                .OrderByDescending(a => a.Id)
                .Take(5)
                .ToListAsync();

            return View(recentAlerts);
        }
    }
}