using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartRouteCampus.Data;
using SmartRouteCampus.Models;
using System.Globalization;
using System.Text.Json;

namespace SmartRouteCampus.Controllers
{
    [Route("Tracking")]
    public class TrackingController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly IHttpClientFactory _httpClientFactory;

        public TrackingController(
            ApplicationDbContext context,
            IConfiguration configuration,
            IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _configuration = configuration;
            _httpClientFactory = httpClientFactory;
        }

        // Main tracking page
        [HttpGet("")]
        [HttpGet("Index")]
        public async Task<IActionResult> Index()
        {
            var buses = await _context.Buses
                .AsNoTracking()
                .OrderBy(b => b.Id)
                .ToListAsync();

            return View("~/Views/Tracking/Index.cshtml", buses);
        }

        // Get registered buses and their assigned routes
        [HttpGet("GetBuses")]
        public async Task<IActionResult> GetBuses()
        {
            var buses = await _context.Buses
                .AsNoTracking()
                .Include(b => b.AssignedRoute)
                .OrderBy(b => b.Id)
                .ToListAsync();

            var result = buses.Select(bus => new
            {
                busId = bus.Id,
                busNumber = bus.BusNumber,
                capacity = bus.Capacity,

                routeName = bus.AssignedRoute?.RouteName ?? "",
                routeId = bus.RouteId,

                startPoint = bus.AssignedRoute?.StartPoint ?? "",
                endPoint = bus.AssignedRoute?.EndPoint ?? "",

                isActive = bus.IsActive,
                routeAssigned = bus.AssignedRoute != null
            });

            return Json(result);
        }

        // Get current GPS coordinates for all buses (used by map refresh)
        [HttpGet("GetLocations")]
        public async Task<IActionResult> GetLocations()
        {
            var buses = await _context.Buses
                .AsNoTracking()
                .OrderBy(b => b.Id)
                .Select(b => new
                {
                    id = b.Id,
                    busNumber = b.BusNumber,
                    capacity = b.Capacity,
                    latitude = b.Latitude,
                    longitude = b.Longitude,
                    isActive = b.IsActive
                })
                .ToListAsync();

            return Json(buses);
        }

        // Update GPS location for a bus
        [HttpPost("UpdateLocation")]
        public async Task<IActionResult> UpdateLocation(int id, double latitude, double longitude)
        {
            var bus = await _context.Buses.FirstOrDefaultAsync(b => b.Id == id);
            if (bus == null)
                return NotFound(new { message = "Bus not found." });

            bus.Latitude = latitude;
            bus.Longitude = longitude;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                id = bus.Id,
                latitude = bus.Latitude,
                longitude = bus.Longitude
            });
        }

        // Get road route for a selected bus
        [HttpGet("GetBusAlternativeRoutes")]
        public async Task<IActionResult> GetBusAlternativeRoutes(int busId)
        {
            var bus = await _context.Buses
                .AsNoTracking()
                .Include(b => b.AssignedRoute)
                .FirstOrDefaultAsync(b => b.Id == busId);

            if (bus == null)
                return NotFound("Bus not found.");

            if (bus.RouteId == null || bus.AssignedRoute == null)
            {
                return BadRequest(
                    "No route assigned to bus " + bus.BusNumber);
            }

            return await BuildRoutePathAsync(
                bus.AssignedRoute,
                bus.BusNumber);
        }

        // Route Management map preview (Fixed to use BusRoutes DbSet)
        [HttpGet("GetRoutePath")]
        public async Task<IActionResult> GetRoutePath(int routeId)
        {
            var route = await _context.BusRoutes
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == routeId);

            if (route == null)
                return NotFound("Route not found.");

            return await BuildRoutePathAsync(route, null);
        }

        // Build actual road route using Mapbox
        private async Task<IActionResult> BuildRoutePathAsync(
            BusRoute route,
            string? busNumber)
        {
            try
            {
                string? token =
                    _configuration["Mapbox:AccessToken"];

                if (string.IsNullOrWhiteSpace(token))
                {
                    return BadRequest(
                        "Mapbox access token is missing in appsettings.json.");
                }

                if (string.IsNullOrWhiteSpace(route.StartPoint) ||
                    string.IsNullOrWhiteSpace(route.EndPoint))
                {
                    return BadRequest(
                        "Route start and end points are required.");
                }

                var client = _httpClientFactory.CreateClient();
                client.Timeout = TimeSpan.FromSeconds(30);

                var places = new List<(string Name, string Type)>
                {
                    (route.StartPoint.Trim(), "start")
                };

                foreach (var stop in SplitStops(route.Stops))
                    places.Add((stop, "stop"));

                places.Add((route.EndPoint.Trim(), "end"));

                var coordinates =
                    new List<(double Lng, double Lat)>();

                var waypoints = new List<object>();
                var warnings = new List<string>();

                foreach (var place in places)
                {
                    var found = await GeocodeAsync(
                        client, token, place.Name);

                    if (found == null)
                    {
                        if (place.Type == "stop")
                        {
                            warnings.Add(
                                "Stop not found: " + place.Name);
                            continue;
                        }

                        return BadRequest(
                            "Mapbox could not find " +
                            place.Type + ": " + place.Name);
                    }

                    coordinates.Add((
                        found.Value.Lng,
                        found.Value.Lat));

                    waypoints.Add(new
                    {
                        name = place.Name,
                        type = place.Type,
                        latitude = found.Value.Lat,
                        longitude = found.Value.Lng
                    });
                }

                if (coordinates.Count > 25)
                    return BadRequest(
                        "Maximum 25 route points allowed.");

                if (coordinates.Count < 2)
                    return BadRequest(
                        "At least two valid points are required.");

                string coordinateText = string.Join(";",
                    coordinates.Select(c =>
                        c.Lng.ToString(CultureInfo.InvariantCulture) +
                        "," +
                        c.Lat.ToString(CultureInfo.InvariantCulture)));

                string url =
                    "https://api.mapbox.com/directions/v5/mapbox/driving/" +
                    coordinateText +
                    "?geometries=geojson&overview=full&steps=false" +
                    "&access_token=" +
                    Uri.EscapeDataString(token);

                var response = await client.GetAsync(url);

                var content =
                    await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    return StatusCode(
                        (int)response.StatusCode,
                        "Mapbox error: " + content);
                }

                using var document = JsonDocument.Parse(content);

                if (!document.RootElement.TryGetProperty(
                        "routes", out var routeResults) ||
                    routeResults.GetArrayLength() == 0)
                {
                    return BadRequest(
                        "No road route returned by Mapbox.");
                }

                return Json(new
                {
                    success = true,
                    busNumber,
                    routeId = route.Id,
                    routeName = route.RouteName,
                    startPoint = route.StartPoint,
                    endPoint = route.EndPoint,
                    waypoints,
                    warnings,
                    routes = routeResults.Clone()
                });
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(
                    502, "Mapbox connection error: " + ex.Message);
            }
            catch (TaskCanceledException)
            {
                return StatusCode(
                    504, "Mapbox request timed out.");
            }
            catch (Exception ex)
            {
                return StatusCode(
                    500, "Tracking error: " + ex.Message);
            }
        }

        // Split intermediate stops
        private static List<string> SplitStops(string? stops)
        {
            if (string.IsNullOrWhiteSpace(stops))
                return new List<string>();

            char[] separators =
                stops.IndexOfAny(new[] { '\n', '\r', ';' }) >= 0
                ? new[] { '\n', '\r', ';' }
                : new[] { ',' };

            return stops.Split(
                separators,
                StringSplitOptions.RemoveEmptyEntries |
                StringSplitOptions.TrimEntries
            ).ToList();
        }

        // Prepare location search text
        private static string BuildSearchText(string place)
        {
            string text = place.Trim();

            if (text.Contains("Saddar",
                StringComparison.OrdinalIgnoreCase))
                return "Saddar, Rawalpindi, Pakistan";

            if (text.Contains("Pakistan",
                StringComparison.OrdinalIgnoreCase))
                return text;

            return text + ", Pakistan";
        }

        // Get location coordinates from Mapbox
        private async Task<(double Lng, double Lat)?> GeocodeAsync(
            HttpClient client,
            string token,
            string place)
        {
            string url =
                "https://api.mapbox.com/geocoding/v5/mapbox.places/" +
                Uri.EscapeDataString(BuildSearchText(place)) +
                ".json?limit=1&country=PK" +
                "&proximity=73.0479,33.6844" +
                "&access_token=" +
                Uri.EscapeDataString(token);

            var response = await client.GetAsync(url);

            string content =
                await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    "Place lookup failed: " + content);
            }

            using var document = JsonDocument.Parse(content);

            if (!document.RootElement.TryGetProperty(
                    "features", out var features) ||
                features.GetArrayLength() == 0)
                return null;

            var center = features[0].GetProperty("center");

            if (center.GetArrayLength() < 2)
                return null;

            return (
                center[0].GetDouble(),
                center[1].GetDouble()
            );
        }
    }
}