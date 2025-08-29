using Ambulance.Areas.Customer.Models;
using Ambulance.Areas.Drivers.Models;
using Ambulance.Data;
using Ambulance.Hubs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using NetTopologySuite.Geometries;   // ✅ Use this instead of System.Device.Location
using System.Linq;

namespace Ambulance.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class RequestController : Controller
    {
        private readonly AmbulanceContext _context;
        private readonly GeometryFactory _geometryFactory;
        private readonly IHubContext<AmbulanceHub> _hub;
        public RequestController(AmbulanceContext db, IHubContext<AmbulanceHub> hub)
        {
            _context = db;
            _geometryFactory = NetTopologySuite.NtsGeometryServices.Instance.CreateGeometryFactory(srid: 4326);
            _hub = hub;
        }

        [HttpGet]
        public IActionResult Emergencyrequest()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Emergencyrequest(AmbulanceRequest model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (model.PickupLatitude == null || model.PickupLongitude == null)
                return BadRequest("Patient location is required.");

            // 1️⃣ Save patient request
            _context.EmergencyRequests.Add(model);
            _context.SaveChanges(); // model.Id is now filled

            // Patient location as point
            var patientPoint = _geometryFactory.CreatePoint(
                new NetTopologySuite.Geometries.Coordinate(model.PickupLongitude.Value, model.PickupLatitude.Value)
            );

            // 2️⃣ Find closest driver
            var drivers = _context.Drivers
                .Where(d => d.IsAvailable && d.CurrentLocation != null)
                .ToList();

            var closestDriver = drivers
                .Select(d =>
                {
                    try
                    {
                        var parts = d.CurrentLocation.Split(',');
                        if (parts.Length != 2) return new { Driver = d, DistanceKm = double.MaxValue };

                        var latPart = parts[0].Split(':')[1].Trim();
                        var lngPart = parts[1].Split(':')[1].Trim();

                        if (double.TryParse(latPart, out double driverLat) &&
                            double.TryParse(lngPart, out double driverLng))
                        {
                            var driverPoint = _geometryFactory.CreatePoint(
                                new NetTopologySuite.Geometries.Coordinate(driverLng, driverLat)
                            );
                            double distanceKm = patientPoint.Distance(driverPoint) * 111.32;
                            return new { Driver = d, DistanceKm = distanceKm };
                        }
                    }
                    catch { }

                    return new { Driver = d, DistanceKm = double.MaxValue };
                })
                .OrderBy(x => x.DistanceKm)
                .FirstOrDefault();

            if (closestDriver == null || closestDriver.DistanceKm == double.MaxValue)
                return NotFound("No available drivers found.");

            // 3️⃣ Create assignment
            var assign = new AmbulanceAssign
            {
                driverId = closestDriver.Driver.Id,
                PatientId = model.Id,
                distancekm = (int)Math.Round(closestDriver.DistanceKm),
                RequestTime = DateTime.UtcNow
            };

            _context.Assign.Add(assign);
            _context.SaveChanges();

            // 4️⃣ Send patient info to driver via SignalR
            var driverCoords = closestDriver.Driver.CurrentLocation?.Split(',');
            double driverLat = 0, driverLng = 0;
            if (driverCoords != null && driverCoords.Length == 2)
            {
                double.TryParse(driverCoords[0].Split(':')[1].Trim(), out driverLat);
                double.TryParse(driverCoords[1].Split(':')[1].Trim(), out driverLng);
            }

      

            // 5️⃣ Redirect patient to tracking page
            return RedirectToAction("Trackambulance", new { assignId = assign.Id });
        }

        public IActionResult Trackambulance(int assignId)
        {
            var assign = _context.Assign.FirstOrDefault(a => a.Id == assignId);
            if (assign == null) return NotFound();

            var driver = _context.Drivers.FirstOrDefault(d => d.Id == assign.driverId);
            var patient = _context.EmergencyRequests.FirstOrDefault(p => p.Id == assign.PatientId);

            double? driverLat = null;
            double? driverLng = null;

            if (!string.IsNullOrEmpty(driver?.CurrentLocation))
            {
                try
                {
                    var parts = driver.CurrentLocation.Split(',');
                    if (parts.Length == 2)
                    {
                        var latPart = parts[0].Split(':')[1].Trim();
                        var lngPart = parts[1].Split(':')[1].Trim();

                        if (double.TryParse(latPart, out double lat))
                            driverLat = lat;

                        if (double.TryParse(lngPart, out double lng))
                            driverLng = lng;
                    }
                }
                catch { }
            }

            var vm = new TrackAmbulanceViewModel
            {
                Assign = assign,
                Driver = driver,
                Patient = patient,
                DriverLatitude = driverLat,
                DriverLongitude = driverLng
            };

            return View(vm);
        }

        public IActionResult Trackambulance2(){
            return View();
        }
    }
}
