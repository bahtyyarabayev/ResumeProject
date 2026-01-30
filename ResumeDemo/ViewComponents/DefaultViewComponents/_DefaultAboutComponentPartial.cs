using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ResumeDemo.Context;

namespace ResumeDemo.ViewComponents.DefaultViewComponents
{
	public class _DefaultAboutComponentPartial:ViewComponent
	{
        private readonly ResumeContext _context; 
        public _DefaultAboutComponentPartial(ResumeContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            var aboutDescription = _context.Abouts
                .Select(x => x.Description)
                .FirstOrDefault();

            ViewBag.AboutDescription = aboutDescription;

            return View();
        }
    }
}
