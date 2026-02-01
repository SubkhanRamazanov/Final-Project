using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIS.Core.Entities;
using SIS.Data.DAL;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentInformationSystems.Areas.Teacher.Controllers
{
    [Area("Teacher")]
    [Authorize(Roles = "Teacher,Admin")]

    public class HomeController : Controller
    {
        private readonly SISDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public HomeController(SISDbContext context,UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
             var currentUser = await _userManager.GetUserAsync(User);
            var user = _context.Users.Where(t => t.Id == currentUser.Id).Include(t => t.UserSubjects).ThenInclude(t => t.Subject).ToList();
           
            return View(user);
        }
        public async Task<IActionResult> GetClases()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            var user = _context.Users.Where(t => t.Id == currentUser.Id).Include(t => t.UserClasses).ThenInclude(i=>i.Class).ToList();

            return View(user);
        }
       
       
        private List<string> GetUserIdsWithRole(string id)
        {
            List<string> getUserIdsWithRole = _context.UserRoles
                                               .Where(a => a.RoleId == id)
                                               .Select(b => b.UserId)
                                               .Distinct()
                                               .ToList();
            return getUserIdsWithRole;
        }
        private List<string> GetUserIdsWithClass(int id)
        {
            List<string> getUserIdsWithClass = _context.UserClasses
                                                 .Where(a => a.ClassId == id)
                                                 .Select(b => b.AppUserId)
                                                 .Distinct()
                                                 .ToList();
            return getUserIdsWithClass;
        }
        private List<string> GetUserIdsWithSubject(int id)
        {
            List<string> getUserIdsWithSubject = _context.UserSubjects
                                                 .Where(a => a.SubjectId == id)
                                                 .Select(b => b.AppUserId)
                                                 .Distinct()
                                                 .ToList();
            return getUserIdsWithSubject;
        }
       
    }
}
