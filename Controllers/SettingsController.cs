using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Mini_Erp_Usnig_asp.net.ViewModels.Settings;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mini_Erp_Using_asp.net.Controllers
{
    [Authorize(Roles = "Admin")] 
    public class SettingsController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public SettingsController(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

       
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var users = _userManager.Users.ToList();
            var userViewModels = new List<UserViewModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                userViewModels.Add(new UserViewModel
                {
                    UserId = user.Id,
                    UserName = user.UserName,
                    Email = user.Email,
                    Roles = roles
                });
            }

            return View(userViewModels);
        }

       
        [HttpGet]
        public async Task<IActionResult> ManageRoles(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            var model = new ManageUserRolesViewModel
            {
                UserId = user.Id,
                UserName = user.UserName
            };

         
            var allRoles = _roleManager.Roles.ToList();

           
            var userRoles = await _userManager.GetRolesAsync(user);

            foreach (var role in allRoles)
            {
                model.Roles.Add(new RoleSelectionViewModel
                {
                    RoleName = role.Name,
                    IsSelected = userRoles.Contains(role.Name)
                });
            }

            return View(model);
        }

      
        [HttpPost]
        public async Task<IActionResult> ManageRoles(ManageUserRolesViewModel model)
        {
            var user = await _userManager.FindByIdAsync(model.UserId);
            if (user == null) return NotFound();

            // Clear existing role assignments before applying the updated selection.
            var currentRoles = await _userManager.GetRolesAsync(user);
            var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);

            if (!removeResult.Succeeded)
            {
                ModelState.AddModelError("", "فشل في إزالة الصلاحيات القديمة");
                return View(model);
            }

           
            var selectedRoles = model.Roles.Where(x => x.IsSelected).Select(y => y.RoleName);

          
            var addResult = await _userManager.AddToRolesAsync(user, selectedRoles);

            if (!addResult.Succeeded)
            {
                ModelState.AddModelError("", "فشل في إضافة الصلاحيات الجديدة");
                return View(model);
            }

            TempData["SuccessMessage"] = "تم تحديث صلاحيات المستخدم بنجاح!";
            return RedirectToAction(nameof(Index));
        }
    }
}