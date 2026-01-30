using Microsoft.AspNetCore.Mvc;
using ResumeDemo.Context;
using ResumeDemo.Models;

namespace ResumeDemo.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ResumeContext _context;

        public DashboardController(ResumeContext context)
        {
            _context = context;
        }

        public IActionResult Dashboard()
        {
            DashboardViewModel model = new DashboardViewModel();
             model.ProjectCount = _context.Portfolios.Count();
             model.ServiceCount = _context.Services.Count();
             model.MessageCount = _context.Messages.Count();
             model.TestimonialCount = _context.Testimonials.Count();
            model.LastProjects = _context.Portfolios.OrderByDescending(x => x.PortfolioId).Take(5).ToList();
            ViewBag.v1 = _context.Messages.Count();
            ViewBag.v2 = _context.Messages.Where(x => x.IsRead == true).Count();
            ViewBag.v3 = _context.Messages.Where(x => x.IsRead == false).Count();
            ViewBag.v4 = _context.Messages.Where(x => x.MessageId == 1).Select(y => y.NameSurname).FirstOrDefault();
            return View(model);
            


        }
    }
}
