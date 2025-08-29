using Ambulance.Areas.Identity.Data;

using Ambulance.Data;
using Ambulance.Hubs;
using Ambulance.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
namespace Ambulance
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var connectionString = builder.Configuration.GetConnectionString("AmbulanceContextConnection") ?? throw new InvalidOperationException("Connection string 'AmbulanceContextConnection' not found.");;

            builder.Services.AddDbContext<AmbulanceContext>(options => options.UseSqlServer(connectionString));

            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.SignIn.RequireConfirmedAccount = true;
            })
.AddEntityFrameworkStores<AmbulanceContext>()
.AddDefaultTokenProviders();  // <-- Add this to register token providers
            builder.Services.AddAuthentication()
    .AddGoogle(options =>
    {
        options.ClientId = "79953224069-rpmpr86t9ojngpv5lj802p61ltarkch6.apps.googleusercontent.com";
        options.ClientSecret = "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";
        options.CallbackPath = "/signin-google"; // Default
    });

            builder.Services.AddScoped<IEmailSender, SendEmail>();

            builder.Services.AddControllersWithViews();
            builder.Services.AddRazorPages();
            builder.Services.AddSession();
            builder.Services.AddSignalR();

            var app = builder.Build();
        
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");

                app.UseHsts();
            }
            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.MapRazorPages();
            app.UseRouting();
            app.UseSession();
            app.UseAuthorization();
            app.UseAuthentication(); 



            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{area=Customer}/{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();
            app.MapHub<AmbulanceHub>("/ambulanceHub");

            app.Run();
        }
    }
}
