using Microsoft.AspNetCore.Mvc;

namespace StudentInformationSystems.Areas.Teacher.ViewComponents
{
    public class TeacherHeaderViewComponent:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
