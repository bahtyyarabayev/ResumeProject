using Microsoft.AspNetCore.Mvc;

namespace ResumeDemo.ViewComponents.DefaultViewComponents
{
	public class _DefaultSidebarComponentPartial:ViewComponent
	{
		public IViewComponentResult Invoke()
		{
			return View();
		}
	}
}
