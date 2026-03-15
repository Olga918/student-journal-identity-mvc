using ASP_NET_CoreIdentityRegistrationAuthorization04_03_26.Data;
using ASP_NET_CoreIdentityRegistrationAuthorization04_03_26.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ASP_NET_CoreIdentityRegistrationAuthorization04_03_26.Controllers
{
    [Authorize]
    public class AchievementsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AchievementsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Challenge();
            }

            var history = await _context.GradeEntries
                .Include(g => g.Subject)
                .Where(g => g.StudentId == userId)
                .OrderByDescending(g => g.GradedAt)
                .ToListAsync();

            var latestBySubject = history
                .GroupBy(g => g.SubjectId)
                .Select(g => g.OrderByDescending(x => x.GradedAt).First())
                .OrderBy(x => x.Subject?.Name)
                .ToList();

            var model = new AchievementOverviewViewModel
            {
                LatestGradesBySubject = latestBySubject,
                GradeHistory = history
            };

            return View(model);
        }
    }
}
