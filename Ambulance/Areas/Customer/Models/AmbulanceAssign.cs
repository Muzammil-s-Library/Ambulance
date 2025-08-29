namespace Ambulance.Areas.Customer.Models
{
    public class AmbulanceAssign
    {
        public int Id { get; set; }
        public int driverId { get; set; }
        public int PatientId { get; set; }    
        public int distancekm { get; set; }
        public DateTime RequestTime { get; set; }

      
   
        

    }
}
