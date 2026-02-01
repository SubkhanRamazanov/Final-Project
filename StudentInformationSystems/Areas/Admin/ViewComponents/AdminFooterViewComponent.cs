using Microsoft.AspNetCore.Mvc;

namespace StudentInformationSystems.Areas.Admin.ViewCompanents
{
    public class AdminFooterViewComponent:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
