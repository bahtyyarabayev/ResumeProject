using Microsoft.AspNetCore.Mvc;
using ResumeDemo.Context;
using ResumeDemo.Entities;

namespace ResumeDemo.Controllers
{
    public class ServiceController : Controller
    {
        private readonly ResumeContext _context;

        public ServiceController(ResumeContext context)
        {
            _context = context;
        }

        public IActionResult ServiceList()
        {
            var values = _context.Services.ToList();
            return View(values);
        }
        [HttpGet]
        public IActionResult CreateService()
        {
            return View();
        }
        [HttpPost]
        public IActionResult CreateService(Service service)
        {
            _context.Services.Add(service);
            _context.SaveChanges();
            return RedirectToAction("ServiceList");
        }
        public IActionResult DeleteService(int id)
        {
            var values = _context.Portfolios.Find(id);
            _context.Portfolios.Remove(values);
            _context.SaveChanges();
            return RedirectToAction("ServiceList");

        }
        [HttpGet]
        public IActionResult UpdateService(int id)
        {
            var values = _context.Services.Find(id);
            return View(values);
        }
        [HttpPost]
        public IActionResult UpdateService(Service service)
        {
            _context.Services.Update(service);
            _context.SaveChanges();
            return RedirectToAction("ServiceList");
        }
    }
}
