using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rattibly.Data;
using Rattibly.Models;
using System.Diagnostics;

namespace Rattibly.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public HomeController(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [Route("Home/NotFound404")]
        public IActionResult NotFound404()
        {
            return View("NotFound404");
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var weekStart = DateTime.Today.AddDays(-6);

            var pendingTasks = await _context.TodoItems
                .Where(t => t.UserId == userId && !t.IsCompleted)
                .OrderByDescending(t => t.IsUrgent)
                .ThenBy(t => t.DueDate ?? DateTime.MaxValue)
                .ThenByDescending(t => t.CreatedAt)
                .ToListAsync();

            var courses = await _context.Courses
                .Where(c => c.UserId == userId)
                .OrderBy(c => c.Code)
                .ToListAsync();

            var recentSessions = await _context.StudySessions
                .Where(s => s.UserId == userId && s.CompletedAt >= weekStart)
                .ToListAsync();

            var pinnedProject = await _context.Projects
                .Where(p => p.UserId == userId && !p.IsCompleted)
                .Include(p => p.Milestones)
                .OrderByDescending(p => p.IsPinned)
                .ThenBy(p => p.DueDate ?? DateTime.MaxValue)
                .ThenByDescending(p => p.CreatedAt)
                .FirstOrDefaultAsync();

            var todayDayIndex = (int)DateTime.Today.DayOfWeek;
            var todaySchedule = await _context.StudyBlocks
                .Where(b => b.UserId == userId && b.DayOfWeekIndex == todayDayIndex)
                .OrderBy(b => b.StartTime)
                .ToListAsync();

            var weeklyMinutes = recentSessions.Sum(s => s.DurationMinutes);
            var activeDays = recentSessions
                .Select(s => s.CompletedAt.Date)
                .Distinct()
                .Count();

            var currentUser = await _userManager.GetUserAsync(User);
            var weeklyGoal = currentUser?.WeeklyStudyGoalHours > 0 ? currentUser.WeeklyStudyGoalHours : 20;

            var vm = new DashboardViewModel
            {
                TotalCredits = courses.Sum(c => c.CreditHours),
                PendingTasksCount = pendingTasks.Count,
                UrgentTasksCount = pendingTasks.Count(t => t.IsUrgent),
                WeeklyStudyHours = Math.Round(weeklyMinutes / 60.0, 1),
                WeeklyStudyGoalHours = weeklyGoal,
                StudyStreakDays = activeDays,
                PriorityTasks = pendingTasks.Take(5).ToList(),
                EnrolledCourses = courses.Take(6).ToList(),
                PinnedProject = pinnedProject,
                TodaySchedule = todaySchedule
            };

            return View(vm);
        }

        [HttpPost]
        [AllowAnonymous]
        public IActionResult SetLanguage(string culture, string returnUrl)
        {
            Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1) }
            );

            return LocalRedirect(returnUrl);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
