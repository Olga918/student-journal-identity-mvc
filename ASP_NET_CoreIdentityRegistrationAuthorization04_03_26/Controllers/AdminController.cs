using ASP_NET_CoreIdentityRegistrationAuthorization04_03_26.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ASP_NET_CoreIdentityRegistrationAuthorization04_03_26.Controllers
{
    [Authorize(Roles = ApplicationRoles.Admin)]
    public class AdminController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AdminController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<IActionResult> Users()
        {
            var users = await _userManager.Users.OrderBy(u => u.Email).ToListAsync();
            var rows = new List<(ApplicationUser User, IList<string> Roles, bool Locked)>();
            foreach (var u in users)
            {
                var roles = await _userManager.GetRolesAsync(u);
                var locked = await _userManager.IsLockedOutAsync(u);
                rows.Add((u, roles, locked));
            }

            ViewBag.UserRows = rows;
            return View(users);
        }

        [HttpGet]
        public async Task<IActionResult> EditUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            var userRoles = await _userManager.GetRolesAsync(user);
            var allRoles = ApplicationRoles.All;

            var model = new AdminUserEditViewModel
            {
                Id = user.Id,
                Email = user.Email ?? "",
                IsLockedOut = await _userManager.IsLockedOutAsync(user),
                LockoutEnd = user.LockoutEnd,
                RoleSelections = allRoles.Select(r => new SelectListItem
                {
                    Text = r,
                    Value = r,
                    Selected = userRoles.Contains(r)
                }).ToList()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUser(AdminUserEditViewModel model, string[]? selectedRoles, bool lockAccount)
        {
            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null) return NotFound();

            selectedRoles ??= Array.Empty<string>();
            var invalid = selectedRoles.Except(ApplicationRoles.All).ToArray();
            if (invalid.Length > 0)
            {
                ModelState.AddModelError(string.Empty, "Invalid role.");
            }

            if (!ModelState.IsValid)
            {
                model.Email = user.Email ?? "";
                model.RoleSelections = ApplicationRoles.All.Select(r => new SelectListItem
                {
                    Text = r,
                    Value = r,
                    Selected = selectedRoles.Contains(r)
                }).ToList();
                return View(model);
            }

            var currentRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, currentRoles);
            if (selectedRoles.Length > 0)
            {
                await _userManager.AddToRolesAsync(user, selectedRoles);
            }
            else
            {
                await _userManager.AddToRoleAsync(user, ApplicationRoles.User);
            }

            if (lockAccount)
            {
                await _userManager.SetLockoutEnabledAsync(user, true);
                await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow.AddYears(100));
            }
            else
            {
                await _userManager.SetLockoutEndDateAsync(user, null);
                await _userManager.SetLockoutEnabledAsync(user, false);
                await _userManager.ResetAccessFailedCountAsync(user);
            }

            TempData["AdminMessage"] = "User updated.";
            return RedirectToAction(nameof(Users));
        }
    }
}
