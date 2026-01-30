using Microsoft.AspNetCore.Mvc;

namespace ResumeDemo.Controllers
{
    public class Default : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
