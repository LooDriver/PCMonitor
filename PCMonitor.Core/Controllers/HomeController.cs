using Microsoft.AspNetCore.Mvc;

namespace PCMonitor.Core.Controllers
{
    public class HomeController : Controller
    {
        [Route("/")]
        public IActionResult Index() => View();
    }
}
