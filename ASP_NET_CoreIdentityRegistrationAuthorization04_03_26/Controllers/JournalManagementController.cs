using ASP_NET_CoreIdentityRegistrationAuthorization04_03_26.Data;
using ASP_NET_CoreIdentityRegistrationAuthorization04_03_26.Models;
using ASP_NET_CoreIdentityRegistrationAuthorization04_03_26.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ASP_NET_CoreIdentityRegistrationAuthorization04_03_26.Controllers
{
    [Authorize]
    public class JournalManagementController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IJournalAccessService _journalAccessService;

        public JournalManagementController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IJournalAccessService journalAccessService)
        {
            _context = context;
            _userManager = userManager;
            _journalAccessService = journalAccessService;
        }

        public async Task<IActionResult> Index()
        {
            if (!await CanManageAsync())
            {
                return Forbid();
            }

            var subjects = await _context.Subjects.OrderBy(s => s.Name).ToListAsync();
            return View(subjects);
        }

        [HttpGet]
        public async Task<IActionResult> CreateSubject()
        {
            if (!await CanManageAsync())
            {
                return Forbid();
            }

            return View(new Subject());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateSubject(Subject model)
        {
            if (!await CanManageAsync())
            {
                return Forbid();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var exists = await _context.Subjects
                .AnyAsync(s => s.Name.ToLower() == model.Name.ToLower());
            if (exists)
            {
                ModelState.AddModelError(string.Empty, "Subject with this name already exists.");
                return View(model);
            }

            _context.Subjects.Add(new Subject { Name = model.Name.Trim() });
            await _context.SaveChangesAsync();

            TempData["JournalStatus"] = "Subject created.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> AssignGrade()
        {
            if (!await CanManageAsync())
            {
                return Forbid();
            }

            var model = await BuildGradeViewModelAsync(new GradeManagementViewModel());
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignGrade(GradeManagementViewModel model)
        {
            if (!await CanManageAsync())
            {
                return Forbid();
            }

            if (!ModelState.IsValid)
            {
                model = await BuildGradeViewModelAsync(model);
                return View(model);
            }

            var selectedUser = await _userManager.FindByIdAsync(model.StudentId);
            var selectedSubject = await _context.Subjects.FirstOrDefaultAsync(s => s.Id == model.SubjectId);
            var currentUser = await _userManager.GetUserAsync(User);

            if (selectedUser == null || selectedSubject == null || currentUser?.Email == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid student, subject or current user.");
                model = await BuildGradeViewModelAsync(model);
                return View(model);
            }

            var entry = new GradeEntry
            {
                StudentId = selectedUser.Id,
                SubjectId = selectedSubject.Id,
                Grade = model.Grade,
                Comment = model.Comment,
                GradedByEmail = currentUser.Email,
                GradedAt = DateTime.UtcNow
            };

            _context.GradeEntries.Add(entry);
            await _context.SaveChangesAsync();

            TempData["JournalStatus"] = "Grade assigned.";
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> CanManageAsync()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            return _journalAccessService.CanManageJournal(currentUser?.Email);
        }

        private async Task<GradeManagementViewModel> BuildGradeViewModelAsync(GradeManagementViewModel model)
        {
            var users = await _userManager.Users
                .OrderBy(u => u.Email)
                .ToListAsync();
            var subjects = await _context.Subjects
                .OrderBy(s => s.Name)
                .ToListAsync();

            model.Students = users
                .Select(u => new SelectListItem
                {
                    Value = u.Id,
                    Text = string.IsNullOrWhiteSpace(u.FirstName) && string.IsNullOrWhiteSpace(u.LastName)
                        ? (u.Email ?? u.UserName ?? "Unknown")
                        : $"{u.FirstName} {u.LastName} ({u.Email})"
                })
                .ToList();

            model.Subjects = subjects
                .Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = s.Name
                })
                .ToList();

            return model;
        }
    }
}
