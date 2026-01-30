using Microsoft.AspNetCore.Mvc;

namespace ResumeDemo.ViewComponents.DefaultViewComponents
{
	public class _DefaultScriptsComponentPartial: ViewComponent
	{
		public IViewComponentResult Invoke()
		{
			return View();
		}
	}
}
