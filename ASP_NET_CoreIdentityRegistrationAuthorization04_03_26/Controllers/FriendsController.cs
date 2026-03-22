using ASP_NET_CoreIdentityRegistrationAuthorization04_03_26.Data;
using ASP_NET_CoreIdentityRegistrationAuthorization04_03_26.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ASP_NET_CoreIdentityRegistrationAuthorization04_03_26.Controllers
{
    [Authorize]
    public class FriendsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public FriendsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User)!;
            var friendIds = await _context.Friendships
                .Where(f => f.UserId == userId)
                .Select(f => f.FriendUserId)
                .ToListAsync();

            var friends = await _userManager.Users
                .Where(u => friendIds.Contains(u.Id))
                .OrderBy(u => u.Email)
                .ToListAsync();

            return View(friends);
        }

        public async Task<IActionResult> Requests()
        {
            var userId = _userManager.GetUserId(User)!;
            var pending = await _context.FriendRequests
                .Include(r => r.Requester)
                .Where(r => r.AddresseeId == userId && r.Status == FriendRequestStatus.Pending)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
            return View(pending);
        }

        [HttpGet]
        public IActionResult Send()
        {
            return View(new SendFriendRequestViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Send(SendFriendRequestViewModel input)
        {
            if (!ModelState.IsValid)
            {
                return View(input);
            }

            var currentId = _userManager.GetUserId(User)!;
            var target = await _userManager.FindByEmailAsync(input.Email.Trim());
            if (target == null)
            {
                ModelState.AddModelError(string.Empty, "User with this email was not found.");
                return View();
            }

            if (target.Id == currentId)
            {
                ModelState.AddModelError(string.Empty, "You cannot add yourself.");
                return View();
            }

            var alreadyFriends = await _context.Friendships
                .AnyAsync(f => f.UserId == currentId && f.FriendUserId == target.Id);
            if (alreadyFriends)
            {
                ModelState.AddModelError(string.Empty, "Already friends.");
                return View();
            }

            var pendingExists = await _context.FriendRequests.AnyAsync(r =>
                r.RequesterId == currentId && r.AddresseeId == target.Id && r.Status == FriendRequestStatus.Pending);
            if (pendingExists)
            {
                ModelState.AddModelError(string.Empty, "Request already sent.");
                return View();
            }

            _context.FriendRequests.Add(new FriendRequest
            {
                RequesterId = currentId,
                AddresseeId = target.Id,
                Status = FriendRequestStatus.Pending
            });
            await _context.SaveChangesAsync();
            TempData["FriendsMessage"] = "Friend request sent.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Accept(int id)
        {
            var userId = _userManager.GetUserId(User)!;
            var request = await _context.FriendRequests.FirstOrDefaultAsync(r =>
                r.Id == id && r.AddresseeId == userId && r.Status == FriendRequestStatus.Pending);
            if (request == null) return NotFound();

            request.Status = FriendRequestStatus.Accepted;

            if (!await _context.Friendships.AnyAsync(f => f.UserId == request.RequesterId && f.FriendUserId == request.AddresseeId))
            {
                _context.Friendships.Add(new Friendship { UserId = request.RequesterId, FriendUserId = request.AddresseeId });
                _context.Friendships.Add(new Friendship { UserId = request.AddresseeId, FriendUserId = request.RequesterId });
            }

            await _context.SaveChangesAsync();
            TempData["FriendsMessage"] = "You are now friends.";
            return RedirectToAction(nameof(Requests));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id)
        {
            var userId = _userManager.GetUserId(User)!;
            var request = await _context.FriendRequests.FirstOrDefaultAsync(r =>
                r.Id == id && r.AddresseeId == userId && r.Status == FriendRequestStatus.Pending);
            if (request == null) return NotFound();

            request.Status = FriendRequestStatus.Rejected;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Requests));
        }
    }
}
