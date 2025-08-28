using Microsoft.AspNetCore.Mvc;

namespace Hien231220770.Controllers
{
    public class HelloWorldController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Exam()
        {
            return View();
        }
    }
}
