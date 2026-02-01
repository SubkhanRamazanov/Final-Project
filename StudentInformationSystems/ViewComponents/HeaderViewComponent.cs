using Microsoft.AspNetCore.Mvc;

namespace StudentInformationSystems.ViewComponents
{
    public class HeaderViewComponent:ViewComponent
    {
        public IViewComponentResult Invoke ()
        {
            return View();
        }
   
    }
}
