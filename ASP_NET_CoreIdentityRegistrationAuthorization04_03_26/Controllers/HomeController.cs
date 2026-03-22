using ASP_NET_CoreIdentityRegistrationAuthorization04_03_26.Models;
using ASP_NET_CoreIdentityRegistrationAuthorization04_03_26.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace ASP_NET_CoreIdentityRegistrationAuthorization04_03_26.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var allPosts = await _context.UserPosts
                .Include(p => p.Author)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            string? currentUserId = null;
            HashSet<string>? friendIds = null;

            if (User.Identity?.IsAuthenticated == true)
            {
                currentUserId = _userManager.GetUserId(User);
                if (!string.IsNullOrEmpty(currentUserId))
                {
                    var ids = await _context.Friendships
                        .Where(f => f.UserId == currentUserId)
                        .Select(f => f.FriendUserId)
                        .ToListAsync();
                    friendIds = ids.ToHashSet();
                }
            }

            bool CanSee(UserPost p)
            {
                if (p.AuthorId == currentUserId) return true;
                if (p.Visibility == PostVisibility.Private) return false;
                if (p.Visibility == PostVisibility.Public)
                    return !p.IsHiddenByModerator;
                if (p.Visibility == PostVisibility.FriendsOnly)
                {
                    if (currentUserId == null || friendIds == null) return false;
                    return friendIds.Contains(p.AuthorId);
                }
                return false;
            }

            var visible = allPosts.Where(CanSee).ToList();
            return View(visible);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
