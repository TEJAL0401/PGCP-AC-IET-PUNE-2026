using Microsoft.AspNetCore.Mvc;

namespace _03Demo_BasicApplication.Controllers
{
    public class DemoController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
