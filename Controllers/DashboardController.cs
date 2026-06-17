using Microsoft.AspNetCore.Mvc;

namespace TaxiConnectSA.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return RedirectToAction("Overview", "Home");
        }
    }
}
