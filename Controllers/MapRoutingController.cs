using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartRouteCampus.Data;
using System.Net.Http;
using System.Text.Json;

namespace SmartRouteCampus.Controllers
{
    public class MapRoutingController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ApplicationDbContext _context;

        public MapRoutingController(
            IConfiguration configuration,
            IHttpClientFactory httpClientFactory,
            ApplicationDbContext context)
        {
            _configuration = configuration;
            _httpClientFactory = httpClientFactory;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Saved routes (added from BusRoute > Create) for the dropdown
            ViewBag.SavedRoutes = await _context.Routes
                .AsNoTracking()
                .ToListAsync();

            // Sirf active buses aur unke assigned routes fetch karein
            var activeBuses = await _context.Buses
                .Include(b => b.AssignedRoute)
                .Where(b => b.IsActive)
                .ToListAsync();

            return View(activeBuses);
        }

        // Converts a place name (e.g. "Saddar, Rawalpindi") into latitude/longitude
        [HttpGet]
        public async Task<IActionResult> Geocode(string q)
        {
            string? token = _configuration["Mapbox:AccessToken"];

            if (string.IsNullOrWhiteSpace(token))
                return BadRequest("Mapbox token is missing.");

            if (string.IsNullOrWhiteSpace(q))
                return BadRequest("Please enter a place name.");

            string url =
                "https://api.mapbox.com/geocoding/v5/mapbox.places/" +
                Uri.EscapeDataString(q.Trim()) +
                ".json?limit=1&country=PK" +
                "&proximity=73.0479,33.6844" +   // prefer results near Islamabad/Rawalpindi
                "&access_token=" + Uri.EscapeDataString(token);

            try
            {
                var client = _httpClientFactory.CreateClient();
                var response = await client.GetAsync(url);
                var content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    return StatusCode((int)response.StatusCode, content);

                using var doc = JsonDocument.Parse(content);

                if (!doc.RootElement.TryGetProperty("features", out var features) ||
                    features.ValueKind != JsonValueKind.Array ||
                    features.GetArrayLength() == 0)
                {
                    return NotFound("Place not found: " + q);
                }

                var first = features[0];
                var center = first.GetProperty("center");

                return Json(new
                {
                    name = first.TryGetProperty("place_name", out var pn)
                        ? pn.GetString()
                        : q,
                    lat = center[1].GetDouble(),
                    lng = center[0].GetDouble()
                });
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(502, "Geocoding connection failed: " + ex.Message);
            }
            catch (TaskCanceledException)
            {
                return StatusCode(504, "Geocoding request timed out.");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAlternativeRoutes(
            double startLat,
            double startLng,
            double endLat,
            double endLng)
        {
            string? token = _configuration["Mapbox:AccessToken"];

            if (string.IsNullOrWhiteSpace(token))
                return BadRequest("Mapbox token is missing.");

            if (startLat < -90 || startLat > 90 ||
                endLat < -90 || endLat > 90 ||
                startLng < -180 || startLng > 180 ||
                endLng < -180 || endLng > 180)
            {
                return BadRequest("Invalid coordinates.");
            }

            string coordinates = $"{startLng},{startLat};{endLng},{endLat}";

            string url =
                "https://api.mapbox.com/directions/v5/mapbox/driving-traffic/" +
                coordinates +
                "?alternatives=true" +
                "&geometries=geojson" +
                "&overview=full" +
                "&steps=true" +
                "&annotations=congestion,congestion_numeric" +
                "&depart_at=now" +
                "&access_token=" + Uri.EscapeDataString(token);

            try
            {
                var client = _httpClientFactory.CreateClient();

                var response = await client.GetAsync(url);
                var content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    return StatusCode((int)response.StatusCode, content);

                return Content(content, "application/json");
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(502, "Routing service connection failed: " + ex.Message);
            }
            catch (TaskCanceledException)
            {
                return StatusCode(504, "Routing service request timed out.");
            }
        }
    }
}