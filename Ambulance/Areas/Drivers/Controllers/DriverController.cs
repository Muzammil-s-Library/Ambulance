using Ambulance.Data;
using Ambulance.Hubs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace Ambulance.Areas.Drivers.Controllers
{
    [Area("Drivers")]
    public class DriverController : Controller
    {
        private readonly AmbulanceContext _context;
        private readonly IHubContext<AmbulanceHub> _hub;

        public DriverController(AmbulanceContext context, IHubContext<AmbulanceHub> hub)
        {
            _context = context;
            _hub = hub;
        }

        public IActionResult Index()
        {
            var driver = _context.Drivers.FirstOrDefault(d => d.Id == 5);
            return View(driver);
        }
        public IActionResult Index1()
        {
            var driver = _context.Drivers.FirstOrDefault(d => d.Id == 5);
            return View(driver);
        }
        // Driver marks location → update DB and notify patient
        [HttpPost]
        public async Task<IActionResult> UpdateLocation(int driverId, double lat, double lng, int assignId)
        {
            var driver = _context.Drivers.FirstOrDefault(d => d.Id == driverId);
            if (driver != null)
            {
                driver.CurrentLocation = $"Lat: {lat}, Lng: {lng}";
                driver.LastUpdated = DateTime.UtcNow;
                _context.SaveChanges();

                // Notify patient in real-time
                await _hub.Clients.Group($"tracking-{assignId}")
                                  .SendAsync("ReceiveDriverLocation", lat, lng);
            }
            return Ok();
        }

    }
}
