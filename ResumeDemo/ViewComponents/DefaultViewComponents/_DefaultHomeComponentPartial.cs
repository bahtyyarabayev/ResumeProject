using Microsoft.AspNetCore.Mvc;

namespace ResumeDemo.ViewComponents.DefaultViewComponents
{
	public class _DefaultHomeComponentPartial:ViewComponent
	{
		public IViewComponentResult Invoke()
		{
			return View();
		}
	}
}
