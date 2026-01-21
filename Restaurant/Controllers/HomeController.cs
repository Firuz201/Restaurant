using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Restaurant.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

      
    }
}
