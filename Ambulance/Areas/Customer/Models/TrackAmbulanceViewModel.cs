using Ambulance.Areas.Drivers.Models;

namespace Ambulance.Areas.Customer.Models
{
    public class TrackAmbulanceViewModel
    {
        public AmbulanceAssign Assign { get; set; }
        public Driver Driver { get; set; }
        public AmbulanceRequest Patient { get; set; }  
        public double? DriverLatitude { get; set; }
        public double? DriverLongitude { get; set; }
    }
}
