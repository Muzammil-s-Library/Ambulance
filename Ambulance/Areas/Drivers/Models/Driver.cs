namespace Ambulance.Areas.Drivers.Models
{
    public class Driver
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string PhoneNumber { get; set; }
        public string VehicleNumber { get; set; }
        public string VehicleType { get; set; }
        public string LicenseNumber { get; set; }
        public bool IsAvailable { get; set; } = true;
        public string? CurrentLocation { get; set; } 
        public string shift { get; set; } = "Day";
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;

    }
}
