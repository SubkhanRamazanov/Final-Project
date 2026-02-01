using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SIS.Core.Entities;
using SIS.Data.DAL;
using System.Threading.Tasks;

namespace StudentInformationSystems.Areas.Admin.ViewCompanents
{
    public class AdminHeaderViewComponent:ViewComponent
    {
      private readonly SISDbContext _context;
        private readonly UserManager<AppUser> _userManager;
        public AdminHeaderViewComponent(SISDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public  async Task<IViewComponentResult> InvokeAsync ()
        {
            
            return View(await _userManager.GetUserAsync(HttpContext.User));
        }
   
    }
}
