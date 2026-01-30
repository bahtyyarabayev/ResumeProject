using Microsoft.AspNetCore.Mvc;

namespace ResumeDemo.ViewComponents.DefaultViewComponents
{
	public class _DefaultPreloaderComponentsPartial:ViewComponent
	{
		public IViewComponentResult Invoke()
		{
			return View();
		}
	}
}
