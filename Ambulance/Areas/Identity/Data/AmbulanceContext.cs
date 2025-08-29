    using Ambulance.Areas.Customer.Models;
    using Ambulance.Areas.Drivers.Models;
    using Ambulance.Areas.Identity.Data;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore;

    namespace Ambulance.Data;

    public class AmbulanceContext : IdentityDbContext<ApplicationUser>
    {
        public AmbulanceContext(DbContextOptions<AmbulanceContext> options)
            : base(options)
        {
        }
        public DbSet<AmbulanceRequest> EmergencyRequests { get; set; }
        public DbSet<Driver> Drivers { get; set; }
        public DbSet<AmbulanceAssign> Assign { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            // Customize the ASP.NET Identity model and override the defaults if needed.
            // For example, you can rename the ASP.NET Identity table names and more.
            // Add your customizations after calling base.OnModelCreating(builder);
        }
    }
