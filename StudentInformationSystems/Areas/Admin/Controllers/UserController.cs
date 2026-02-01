using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using SIS.Business.Implementations.Utilities.File;
using SIS.Business.ViewModel;
using SIS.Core.Entities;
using SIS.Data.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentInformationSystems.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly SISDbContext _context;
        private readonly UserManager<AppUser> _userManager;
        private readonly IWebHostEnvironment _env;

        public UserController(SISDbContext context, UserManager<AppUser> userManager, IWebHostEnvironment env)
        {
            _context = context;
            _userManager = userManager;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
           var listUsers = _context.Users.Take(0).ToList();
            var userRolesViewModel = new List<UserSearchInfoVM>();
            foreach (var user in listUsers)
            {
                var thisViewModel = new UserSearchInfoVM();
                thisViewModel.Id = user.Id;
                thisViewModel.ImageUrl = user.ImageUrl;
                thisViewModel.FullName = user.FullName + " " + user.Surname;

                thisViewModel.Role = await GetUserRoles(user);
                userRolesViewModel.Add(thisViewModel);
            }
            return View(userRolesViewModel);
        }

        public IActionResult GettAllStudents()
        {
            List<string> getStudentToUserIds = GetUserIdsWithRole("ed233a5e-00c5-4026-9d91-f388f57f7e96");
            var studentList = GetUserList(getStudentToUserIds);
            return View(studentList);
        }

        public IActionResult GetAllTeacher()
        {
            List<string> getTeacherToUserIds = GetUserIdsWithRole("0be29500-dbd4-4c32-9834-2165fcef59b8");
            var teacherList = GetUserList(getTeacherToUserIds);
            return View(teacherList);
        }
        public IActionResult GetAllAdmin()
        {
            List<string> getAdminToUserIds = GetUserIdsWithRole("3c9f2917-6039-4819-92a0-549224a60a67");
            var adminList = GetUserList(getAdminToUserIds);
            return View(adminList);
        }

        public IActionResult CreateUser()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateUser(CreateUserVM register)
        {
            if (!ModelState.IsValid) return View(register);
            if (ModelState["Photo"].ValidationState == ModelValidationState.Invalid) return View();
            if (!register.Photo.CheckFileType("image/"))
            {
                ModelState.AddModelError("Photo", "Secilmis faylin novu Ferqlidir!");
                return View();
            }
            if (!register.Photo.CheckFileSize(200))
            {
                ModelState.AddModelError("Photo", "Secilmis faylin Olcusu boyukdur!");
                return View();
            }
            string fileName = await register.Photo.SaveFile(_env.WebRootPath, "assets", "img", "Students");

            AppUser newUser = new AppUser
            {
                FullName = register.Name,
                Surname = register.Surename,
                ImageUrl = fileName,
                Email = register.Email,
                UserName = register.Username,

            };
            var identityRessult = await _userManager.CreateAsync(newUser, "School123@");
            if (identityRessult.Succeeded)
            {

                await _userManager.AddToRoleAsync(newUser, register.Role);
                TempData["Success"] = $"{register.Role} Created";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                foreach (var error in identityRessult.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
                return View(register);
            }
        }


        public IActionResult VisualizeUserResult()
        {
            return Json(UserList());
        }
        public List<ChartUserVM> UserList()
        {
            List<string> getStudentToUserIds = GetUserIdsWithRole("714e6bd5-9f38-4967-8fa6-960fbf4a8b8e");
            var studentCount = GetUserList(getStudentToUserIds).Count();

            List<string> getTeacherToUserIds = GetUserIdsWithRole("e03ccd0c-98bf-48de-9455-190e54eda889");
            var teacherCount = GetUserList(getTeacherToUserIds).Count();

            var userCount = _context.Users.Where(u => u.IsStaus == true).Count();
            var adminCount = userCount - (teacherCount + studentCount);

            List<ChartUserVM> userList = new List<ChartUserVM>();
            userList.Add(new ChartUserVM()
            {
                RoleName = "Student",
                Count = studentCount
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
            var users = _context.Users.Where(a => Ids.Any(c => c == a.Id))
                                           .ToList();
            return users;
        }
        public async Task<IActionResult> GetUsers(string uniqueName)
        {
            var listUsers = _context.Users.Where(u => u.UserName.Contains(uniqueName));
            var userRolesViewModel = new List<UserSearchInfoVM>();
            foreach (var user in listUsers)
            {
                var thisViewModel = new UserSearchInfoVM();
                thisViewModel.Id = user.Id;
                thisViewModel.ImageUrl = user.ImageUrl;
                thisViewModel.FullName = user.FullName +" "+user.Surname;

                thisViewModel.Role = await GetUserRoles(user);
                userRolesViewModel.Add(thisViewModel);
            }
            return PartialView("_SearchUsersPartial", userRolesViewModel);
        }
        private async Task<List<string>> GetUserRoles(AppUser user)
        {
            bool check = User.IsInRole("Admin");
            if (this.User.IsInRole("Admin"))
            {
                return new List<string>(await _userManager.GetRolesAsync(user));
            }
            else
            {
                return new List<string>(await _userManager.GetRolesAsync(user));
            }
        }

        public async Task<IActionResult> GetUserInfo(string userId)
        {
            var user = _context.Users.Include(i => i.UserClasses).ThenInclude(i => i.Class).ThenInclude(i => i.SubjectClasses).ThenInclude(i => i.Subject).ThenInclude(i=>i.UserSubjects).FirstOrDefault(i => i.Id == userId);
            if (user == null) NotFound();
            string userRoles = String.Join(", ", (await _userManager.GetRolesAsync(user)).ToList());
            ViewBag.Roles = userRoles;
            return View(user);
        }
        public async Task<IActionResult> UserDeactive(string userId)
        {
            var user = _context.Users.Where(i => i.Id == userId).FirstOrDefault();
            if (user == null) return NotFound();
            string userRoles = String.Join(", ", (await _userManager.GetRolesAsync(user)).ToList());
            if (user.IsStaus == true)
            {
                user.IsStaus = false;

                await _context.SaveChangesAsync();
                TempData["Error"] = "User Deactived";
                if (userRoles=="Student")
                {
                    return RedirectToAction(nameof(GettAllStudents));
                }
                else
                {
                    return RedirectToAction(nameof(GetAllTeacher));
                }
               
            }
            else
            {
                user.IsStaus = true;

                await _context.SaveChangesAsync();
                TempData["Success"] = "User Actived";
                if (userRoles == "Student")
                {
                    return RedirectToAction(nameof(GettAllStudents));
                }
                else
                {
                    return RedirectToAction(nameof(GetAllTeacher));
                }
            }
        }
     
        public async Task<ActionResult> DeleteAdmin(string id)
        {
           
                if (id == null) return NotFound();
                var user = await _userManager.FindByIdAsync(id);
            var rolesForUser = await _userManager.GetRolesAsync(user);
                if (rolesForUser.Count() > 0)
                {
                    foreach (var item in rolesForUser.ToList())
                    {
                        // item should be the name of the role
                        var result = await _userManager.RemoveFromRoleAsync(user, item);
                    }
                }

                await _userManager.DeleteAsync(user);


            await _context.SaveChangesAsync();
            return RedirectToAction("GetAllAdmin");
        }
       
            
            
        }

    }
           
       
    

