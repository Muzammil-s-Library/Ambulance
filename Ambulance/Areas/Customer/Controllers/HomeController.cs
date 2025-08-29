using Microsoft.AspNetCore.Mvc;

namespace Ambulance.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    
        public IActionResult About()
        {
            return View();
        }
        public IActionResult Ambulancecosts()
        {
            return View();
        }
        public IActionResult Ambulancetypes()
        {
            return View();
        }
        public IActionResult Contact()
        {
            return View();
        }
        public IActionResult Driverslist()
        {
            return View();
        }
        public IActionResult Feedback()
        {
            return View();
        }
        public IActionResult Gallery()
        {
            return View();
        }
     
      
    }
}
