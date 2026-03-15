using ASP_NET_CoreIdentityRegistrationAuthorization04_03_26.Data;
using ASP_NET_CoreIdentityRegistrationAuthorization04_03_26.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ASP_NET_CoreIdentityRegistrationAuthorization04_03_26.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public ProfileController(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            var model = new ProfileViewModel
            {
                Email = user.Email ?? string.Empty,
                FullName = user.FullName,
                FirstName = user.FirstName ?? string.Empty,
                LastName = user.LastName ?? string.Empty,
                BirthYear = user.BirthYear,
                MyPosts = await _context.BlogPosts
                    .Where(p => p.AuthorId == user.Id)
                    .OrderByDescending(p => p.PublishedAt)
                    .ToListAsync()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ProfileViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            if (!ModelState.IsValid)
            {
                model.Email = user.Email ?? string.Empty;
                model.MyPosts = await _context.BlogPosts
                    .Where(p => p.AuthorId == user.Id)
                    .OrderByDescending(p => p.PublishedAt)
                    .ToListAsync();
                return View(model);
            }

            user.FullName = model.FullName;
            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            if (string.IsNullOrWhiteSpace(user.FullName))
            {
                user.FullName = $"{model.FirstName} {model.LastName}".Trim();
            }
            user.BirthYear = model.BirthYear;
            if (!string.Equals(user.Email, model.Email, StringComparison.OrdinalIgnoreCase))
            {
                user.Email = model.Email;
                user.UserName = model.Email;
            }

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                model.Email = user.Email ?? string.Empty;
                model.MyPosts = await _context.BlogPosts
                    .Where(p => p.AuthorId == user.Id)
                    .OrderByDescending(p => p.PublishedAt)
                    .ToListAsync();
                return View(model);
            }

            TempData["ProfileStatus"] = "Profile updated successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
