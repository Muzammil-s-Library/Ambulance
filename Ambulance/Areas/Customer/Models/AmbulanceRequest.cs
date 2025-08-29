using System.ComponentModel.DataAnnotations;

namespace Ambulance.Areas.Customer.Models
{
    public class AmbulanceRequest
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Emergency Type")]
        public string? EmergencyType { get; set; }

        [Required]
        [Display(Name = "Patient Name")]
        public string? PatientName { get; set; }

        [Required]
        [Phone]
        [Display(Name = "Contact Number")]
        public string ContactNumber { get; set; }

        [Required]
        [Display(Name = "Pickup Address")]
        public string? PickupAddress { get; set; }

        [Display(Name = "Hospital Preference (Optional)")]
        public string? HospitalPreference { get; set; }

        [Display(Name = "Additional Information")]
        public string? AdditionalInfo { get; set; }

        // Coordinates (hidden but needed for nearest ambulance search)
        public double? PickupLatitude { get; set; }
        public double? PickupLongitude { get; set; }

        public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
    }   
}
