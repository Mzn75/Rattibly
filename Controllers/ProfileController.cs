using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rattibly.Data;
using Rattibly.Models;

namespace Rattibly.Controllers
{
    [Authorize]
    [Route("Profile")]
    public class ProfileController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public ProfileController(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet("")]
        [HttpGet("Index")]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("SignIn", "Account");

            var userId = user.Id;
            var weekStart = DateTime.Today.AddDays(-6);

            var courses = await _context.Courses.Where(c => c.UserId == userId).ToListAsync();
            var completedTasks = await _context.TodoItems.CountAsync(t => t.UserId == userId && t.IsCompleted);
            var pendingAssignments = await _context.Assignments.CountAsync(a => a.UserId == userId && !a.IsSubmitted);
            var activeProjects = await _context.Projects.CountAsync(p => p.UserId == userId && !p.IsCompleted);
            var sessions = await _context.StudySessions.Where(s => s.UserId == userId).ToListAsync();

            var totalMinutes = sessions.Sum(s => s.DurationMinutes);
            var weeklyMinutes = sessions.Where(s => s.CompletedAt >= weekStart).Sum(s => s.DurationMinutes);

            var displayName = !string.IsNullOrWhiteSpace(user.FullName) ? user.FullName : (user.Email ?? "Student");
            var parts = displayName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var initials = parts.Length > 1
                ? $"{char.ToUpperInvariant(parts[0][0])}{char.ToUpperInvariant(parts[^1][0])}"
                : displayName[..Math.Min(2, displayName.Length)].ToUpperInvariant();

            var vm = new ProfileViewModel
            {
                FullName = user.FullName,
                Email = user.Email ?? "",
                AcademicTrack = user.AcademicTrack,
                University = user.University,
                AcademicYear = user.AcademicYear,
                Bio = user.Bio,
                Initials = initials,
                EnrolledCoursesCount = courses.Count,
                TotalCredits = courses.Sum(c => c.CreditHours),
                CompletedTasksCount = completedTasks,
                PendingAssignmentsCount = pendingAssignments,
                ActiveProjectsCount = activeProjects,
                TotalStudySessions = sessions.Count,
                TotalStudyHours = Math.Round(totalMinutes / 60.0, 1),
                WeeklyStudyHours = Math.Round(weeklyMinutes / 60.0, 1),
                WeeklyStudyGoalHours = user.WeeklyStudyGoalHours > 0 ? user.WeeklyStudyGoalHours : 20
            };

            return View(vm);
        }

        [HttpPost("UpdateProfile")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.FullName))
                return BadRequest(new { success = false, message = "Full name is required." });

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            user.FullName = request.FullName.Trim();
            user.AcademicTrack = string.IsNullOrWhiteSpace(request.AcademicTrack) ? null : request.AcademicTrack.Trim();
            user.University = string.IsNullOrWhiteSpace(request.University) ? null : request.University.Trim();
            user.AcademicYear = string.IsNullOrWhiteSpace(request.AcademicYear) ? null : request.AcademicYear.Trim();
            user.Bio = string.IsNullOrWhiteSpace(request.Bio) ? null : request.Bio.Trim();

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                var err = result.Errors.FirstOrDefault()?.Description ?? "Could not update profile.";
                return BadRequest(new { success = false, message = err });
            }

            var parts = user.FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var initials = parts.Length > 1
                ? $"{char.ToUpperInvariant(parts[0][0])}{char.ToUpperInvariant(parts[^1][0])}"
                : user.FullName[..Math.Min(2, user.FullName.Length)].ToUpperInvariant();

            return Ok(new
            {
                success = true,
                fullName = user.FullName,
                academicTrack = user.AcademicTrack ?? "General Track",
                initials
            });
        }

        public record UpdateProfileRequest(
            string FullName,
            string? AcademicTrack,
            string? University,
            string? AcademicYear,
            string? Bio
        );
    }
}
