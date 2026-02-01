using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SIS.Business.ViewModel;
using SIS.Core.Entities;
using System;
using System.Threading.Tasks;

namespace StudentInformationSystems.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProfilController : Controller
    {
        private readonly SignInManager<AppUser> _signInManager;
        private readonly UserManager<AppUser> _userManager;

        public ProfilController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            return View(user);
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
            TempData["Success"] = "Password Changed";
            return RedirectToAction(nameof(Index));
        }

    }
}
