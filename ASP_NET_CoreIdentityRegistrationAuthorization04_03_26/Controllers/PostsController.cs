using ASP_NET_CoreIdentityRegistrationAuthorization04_03_26.Data;
using ASP_NET_CoreIdentityRegistrationAuthorization04_03_26.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ASP_NET_CoreIdentityRegistrationAuthorization04_03_26.Controllers
{
    [Authorize]
    public class PostsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public PostsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> MyPosts()
        {
            var userId = _userManager.GetUserId(User);
            var posts = await _context.UserPosts
                .Where(p => p.AuthorId == userId)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
            return View(posts);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new UserPost { Visibility = PostVisibility.Public });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserPost model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            model.AuthorId = _userManager.GetUserId(User)!;
            model.CreatedAt = DateTime.UtcNow;
            model.IsHiddenByModerator = false;
            _context.UserPosts.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(MyPosts));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var userId = _userManager.GetUserId(User);
            var post = await _context.UserPosts.FirstOrDefaultAsync(p => p.Id == id);
            if (post == null) return NotFound();

            var isOwner = post.AuthorId == userId;
            var isMod = User.IsInRole(ApplicationRoles.Moderator) || User.IsInRole(ApplicationRoles.Admin);
            if (!isOwner && !(isMod && post.Visibility == PostVisibility.Public))
            {
                return Forbid();
            }

            return View(post);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UserPost model)
        {
            if (id != model.Id) return BadRequest();

            var userId = _userManager.GetUserId(User);
            var post = await _context.UserPosts.FirstOrDefaultAsync(p => p.Id == id);
            if (post == null) return NotFound();

            var isOwner = post.AuthorId == userId;
            var isMod = User.IsInRole(ApplicationRoles.Moderator) || User.IsInRole(ApplicationRoles.Admin);

            if (!isOwner && !(isMod && post.Visibility == PostVisibility.Public))
            {
                return Forbid();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            post.Title = model.Title;
            post.Content = model.Content;
            post.UpdatedAt = DateTime.UtcNow;
            if (isOwner)
            {
                post.Visibility = model.Visibility;
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(isOwner ? nameof(MyPosts) : nameof(Moderate));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = _userManager.GetUserId(User);
            var post = await _context.UserPosts.FirstOrDefaultAsync(p => p.Id == id);
            if (post == null) return NotFound();
            if (post.AuthorId != userId) return Forbid();

            _context.UserPosts.Remove(post);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(MyPosts));
        }

        [Authorize(Roles = $"{ApplicationRoles.Moderator},{ApplicationRoles.Admin}")]
        public async Task<IActionResult> Moderate()
        {
            var posts = await _context.UserPosts
                .Include(p => p.Author)
                .Where(p => p.Visibility == PostVisibility.Public)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
            return View(posts);
        }

        [Authorize(Roles = $"{ApplicationRoles.Moderator},{ApplicationRoles.Admin}")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleHide(int id)
        {
            var post = await _context.UserPosts.FirstOrDefaultAsync(p => p.Id == id && p.Visibility == PostVisibility.Public);
            if (post == null) return NotFound();

            post.IsHiddenByModerator = !post.IsHiddenByModerator;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Moderate));
        }
    }
}
