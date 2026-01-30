using Microsoft.AspNetCore.Mvc;

namespace ResumeDemo.Controllers
{
    public class AdminLayoutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
