using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIS.Business.ViewModel;
using SIS.Core.Entities;
using SIS.Data.DAL;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace StudentInformationSystems.Controllers
{
    public class AccountController : Controller
    {
        private readonly SISDbContext _context;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AccountController(SISDbContext context,
                               UserManager<AppUser> userManager,
                               SignInManager<AppUser> signInManager, 
                               RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
        }

        [Authorize]
        public async Task<IActionResult> Index()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            var user = _context.Users.Include(i => i.UserClasses).ThenInclude(i => i.Class).FirstOrDefault(i => i.Id == currentUser.Id);
            return View(user);
        }
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginVM login)
        {
            if (!ModelState.IsValid) return View(login);
            var user = await _userManager.FindByNameAsync(login.UserName);
            if (user == null)
            {
                ModelState.AddModelError(String.Empty, "Name or password wrong!!");
            }
            var result = await _signInManager.PasswordSignInAsync(login.UserName, login.Password, false, false);
            if (!result.Succeeded)
            {
                ModelState.AddModelError(String.Empty, "Name or password wrong!!");
                return View(login);
            }
            if (user.IsStaus==false)
            {
                ModelState.AddModelError(String.Empty, "Your profile has been deactivated");
                return View(login);
            }
            TempData["Fullname"] = user.FullName + " " + user.Surname;
            if (await _userManager.IsInRoleAsync(user, "Admin"))
                {
                   return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
                }else if(await _userManager.IsInRoleAsync(user, "Teacher"))
                           {
                                return RedirectToAction("Index", "Home", new { area = "Teacher" });
                           }
                return RedirectToAction("Index");
        }



        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }

        public IActionResult ChangePassword()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordVM changePassword)
        {
            if (!ModelState.IsValid) return View(changePassword);
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();
            var result = await _userManager.ChangePasswordAsync(user, changePassword.CurrentPassword, changePassword.NewPassword);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(String.Empty, error.Description);
                    return View(changePassword);
                }
            }
            await _signInManager.RefreshSignInAsync(user);
            ViewBag.IsSucceed = true;
            TempData["Success"] = "Password changed";
            return RedirectToAction(nameof(Index));
        }
        #region CreateRoleMethod

        //public async Task<IActionResult> CreateRole()
        //{
        //    foreach (var role in Enum.GetValues(typeof(UserRoles)))
        //    {
        //        if (!await _roleManager.RoleExistsAsync(role.ToString()))
        //        {
        //            await _roleManager.CreateAsync(new IdentityRole { Name = role.ToString() });
        //        }
        //    }
        //    return Json("OK");
        //}
        #endregion


        #region To create a first user:
        public async Task<IActionResult> OneUserRegister()
        {
            AppUser stu = new AppUser
            {
                Id = "09908ac7-7f80-462a-837e-47e4b3391c54",
                UserName = "Fidan",
                Email = "bossss.baroo@gmail.com",
                IsStaus = true,
                Surname = "Aliyeva",
                FatherName = "xxxxx",
                FullName = "Fidan"
            };

            var result = await _userManager.CreateAsync(stu, "Admin123@");
            
            await _context.SaveChangesAsync();
			await _userManager.AddToRoleAsync(stu, UserRoles.Student.ToString());
			await _context.SaveChangesAsync();
			return Json(stu);
        }
        #endregion

    }
    #region UserRoleEnum
    public enum UserRoles
    {
        Admin,
        Teacher,
        Student
    }
    #endregion

}
