using Microsoft.AspNetCore.Mvc;

namespace ResumeDemo.ViewComponents.DefaultViewComponents
{
	public class _DefaultHeadComponentPartial:ViewComponent
	{
		public IViewComponentResult Invoke()
		{
			return View();
		}
	}
}
