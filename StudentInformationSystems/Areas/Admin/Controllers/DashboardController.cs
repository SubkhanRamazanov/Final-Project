using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIS.Business.ViewModel;
using SIS.Core.Entities;
using SIS.Data.DAL;
using System.Collections.Generic;
using System.Linq;

namespace StudentInformationSystems.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly SISDbContext _context;

        public DashboardController(SISDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            List<string> getStudentToUserIds = GetUserIdsWithRole("ed233a5e-00c5-4026-9d91-f388f57f7e96");
            var StudentUser = GetUserList(getStudentToUserIds).Count();
            ViewBag.StudentsCount = StudentUser;

            List<string> getTeacherToUserIds = GetUserIdsWithRole("0be29500-dbd4-4c32-9834-2165fcef59b8");
            var teacherUser = GetUserList(getTeacherToUserIds).Count();
            ViewBag.TeachersCount = teacherUser;

            var subjecCount = _context.Subjects.Where(s => s.IsDeleted == false).Count();
            ViewBag.SubjectCount= subjecCount;

            var classCount = _context.Clases.Where(c => c.IsDeleted == false).Count();
            ViewBag.ClasesCount = classCount;
            return View();
        }
        public IActionResult VisualizeUserResult()
        {
            return Json(UserList());
        }
        public List<ChartUserVM> UserList()
        {
            List<string> getStudentToUserIds = GetUserIdsWithRole("ed233a5e-00c5-4026-9d91-f388f57f7e96");
            var studentCount = GetUserList(getStudentToUserIds).Count();

            List<string> getTeacherToUserIds = GetUserIdsWithRole("0be29500-dbd4-4c32-9834-2165fcef59b8");
            var teacherCount = GetUserList(getTeacherToUserIds).Count();

            var userCount = _context.Users.Where(u => u.IsStaus == true).Count();
            var adminCount = userCount - (teacherCount + studentCount);

            List<ChartUserVM> userList = new List<ChartUserVM>();
            userList.Add(new ChartUserVM()
            {
                RoleName= "Student",
                Count= studentCount
            });
            userList.Add(new ChartUserVM()
            {
                RoleName = "Teacher",
                Count = teacherCount
            });
            userList.Add(new ChartUserVM()
            {
                RoleName = "Administrator",
                Count = adminCount
            });
            return userList;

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

        private List<AppUser> GetUserList(List<string> Ids)
        {
            var users = _context.Users.Where(a => a.IsStaus == true && Ids.Any(c => c == a.Id))
                                           .ToList();
            return users;
        }
    }
}
