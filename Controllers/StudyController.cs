using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rattibly.Data;
using Rattibly.Models;
using System.Text.RegularExpressions;

namespace Rattibly.Controllers
{
    [Authorize]
    public class StudyController : Controller
    {
        // Database Context & User Manager
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public StudyController(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // ==================== Study Log ====================
        [HttpGet]
        public async Task<IActionResult> StudyLog()
        {
            var userId = _userManager.GetUserId(User);
            var sessions = await _context.StudySessions
                .Where(s => s.UserId == userId)
                .OrderByDescending(s => s.CompletedAt)
                .Take(50)
                .ToListAsync();

            return View(sessions);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LogSession([FromBody] LogSessionRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.SubjectName))
                return BadRequest(new { success = false, message = "Please enter the subject you studied." });

            if (request.DurationMinutes < 1)
                return BadRequest(new { success = false, message = "Session must be at least 1 minute long." });

            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var session = new StudySession
            {
                UserId = userId,
                SubjectName = request.SubjectName.Trim(),
                TopicNotes = string.IsNullOrWhiteSpace(request.TopicNotes) ? null : request.TopicNotes.Trim(),
                DurationMinutes = request.DurationMinutes,
                CompletedAt = DateTime.Now
            };

            _context.StudySessions.Add(session);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                id = session.Id,
                subjectName = session.SubjectName,
                topicNotes = session.TopicNotes ?? "Focused Study Session",
                durationMinutes = session.DurationMinutes,
                dateLabel = session.CompletedAt.ToString("MMM dd · hh:mm tt")
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteSession(int id)
        {
            var userId = _userManager.GetUserId(User);
            var session = await _context.StudySessions
                .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);

            if (session == null)
                return NotFound();

            _context.StudySessions.Remove(session);
            await _context.SaveChangesAsync();

            return Ok(new { success = true });
        }
        public record LogSessionRequest(string SubjectName, string? TopicNotes, int DurationMinutes);


        // ==================== To Do ====================
        [HttpGet]
        public async Task<IActionResult> ToDo()
        {
            var userId = _userManager.GetUserId(User);

            ViewBag.Courses = await _context.Courses
                .Where(c => c.UserId == userId)
                .OrderBy(c => c.Code)
                .ToListAsync();

            var tasks = await _context.TodoItems
                .Where(t => t.UserId == userId)
                .OrderBy(t => t.IsCompleted)
                .ThenByDescending(t => t.IsUrgent)
                .ThenBy(t => t.DueDate ?? DateTime.MaxValue)
                .ThenByDescending(t => t.CreatedAt)
                .ToListAsync();

            return View(tasks);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateTask([FromBody] CreateTodoRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Title))
                return BadRequest(new { success = false, message = "Task title is required." });

            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var item = new TodoItem
            {
                UserId = userId,
                Title = request.Title.Trim(),
                CourseCode = string.IsNullOrWhiteSpace(request.CourseCode) ? "General" : request.CourseCode.Trim(),
                ColorToken = string.IsNullOrWhiteSpace(request.ColorToken) ? "--sn-primary" : request.ColorToken.Trim(),
                IsUrgent = request.IsUrgent,
                DueDate = request.DueDate,
                CreatedAt = DateTime.UtcNow
            };

            _context.TodoItems.Add(item);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                id = item.Id,
                title = item.Title,
                courseCode = item.CourseCode,
                colorToken = item.ColorToken,
                isUrgent = item.IsUrgent,
                dueDateLabel = item.DueDate.HasValue
                    ? item.DueDate.Value.ToString("MMM dd")
                    : "No due date"
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleTask(int id)
        {
            var userId = _userManager.GetUserId(User);
            var item = await _context.TodoItems
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

            if (item == null)
                return NotFound();

            item.IsCompleted = !item.IsCompleted;
            await _context.SaveChangesAsync();

            return Ok(new { success = true, isCompleted = item.IsCompleted });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var userId = _userManager.GetUserId(User);
            var item = await _context.TodoItems
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

            if (item == null)
                return NotFound();

            _context.TodoItems.Remove(item);
            await _context.SaveChangesAsync();

            return Ok(new { success = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ClearCompleted()
        {
            var userId = _userManager.GetUserId(User);
            var completedItems = await _context.TodoItems
                .Where(t => t.UserId == userId && t.IsCompleted)
                .ToListAsync();

            if (completedItems.Any())
            {
                _context.TodoItems.RemoveRange(completedItems);
                await _context.SaveChangesAsync();
            }

            return Ok(new { success = true, removedCount = completedItems.Count });
        }

        public record CreateTodoRequest(
            string Title,
            string? CourseCode,
            string? ColorToken,
            bool IsUrgent,
            DateTime? DueDate
        );

        // ==================== Courses ====================
        [HttpGet]
        public async Task<IActionResult> Courses()
        {
            var userId = _userManager.GetUserId(User);

            var courses = await _context.Courses
                .Where(c => c.UserId == userId)
                .OrderBy(c => c.Code)
                .ToListAsync();

            return View(courses);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCourse([FromBody] CreateCourseRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Code) || string.IsNullOrWhiteSpace(request.Name))
                return BadRequest(new { success = false, message = "Course code and name are required." });

            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var cleanHex = (request.ColorHex ?? "#2A7B76").Trim();
            if (!Regex.IsMatch(cleanHex, "^#([A-Fa-f0-9]{6})$"))
                cleanHex = "#2A7B76";

            var course = new Course
            {
                UserId = userId,
                Code = request.Code.Trim().ToUpperInvariant(),
                Name = request.Name.Trim(),
                CreditHours = Math.Clamp(request.CreditHours, 0, 12),
                Instructor = string.IsNullOrWhiteSpace(request.Instructor) ? null : request.Instructor.Trim(),
                ColorHex = cleanHex.ToUpperInvariant(),
                CreatedAt = DateTime.UtcNow
            };

            _context.Courses.Add(course);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                id = course.Id,
                code = course.Code,
                name = course.Name,
                creditHours = course.CreditHours,
                instructor = course.Instructor ?? "Self-Paced / TBA",
                colorHex = course.ColorHex
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            var userId = _userManager.GetUserId(User);
            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

            if (course == null)
                return NotFound();

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();

            return Ok(new { success = true });
        }

        public record CreateCourseRequest(
            string Code,
            string Name,
            int CreditHours,
            string? Instructor,
            string? ColorHex
        );


        // ==================== Assignments ====================
        [HttpGet]
        public async Task<IActionResult> Assignments()
        {
            var userId = _userManager.GetUserId(User);

            ViewBag.Courses = await _context.Courses
                .Where(c => c.UserId == userId)
                .OrderBy(c => c.Code)
                .ToListAsync();

            var assignments = await _context.Assignments
                .Where(a => a.UserId == userId)
                .OrderBy(a => a.IsSubmitted)
                .ThenBy(a => a.DueAt)
                .ToListAsync();

            return View(assignments);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAssignment([FromBody] CreateAssignmentRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Title))
                return BadRequest(new { success = false, message = "Assignment title is required." });

            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var dueAt = request.DueAt ?? DateTime.Today.AddDays(1).AddHours(23).AddMinutes(59);

            var item = new AssignmentItem
            {
                UserId = userId,
                Title = request.Title.Trim(),
                CourseCode = string.IsNullOrWhiteSpace(request.CourseCode) ? "General" : request.CourseCode.Trim(),
                ColorToken = string.IsNullOrWhiteSpace(request.ColorToken) ? "--sn-primary" : request.ColorToken.Trim(),
                Category = string.IsNullOrWhiteSpace(request.Category) ? "Assignment" : request.Category.Trim(),
                WeightPercent = Math.Clamp(request.WeightPercent, 0, 100),
                DueAt = dueAt,
                Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            _context.Assignments.Add(item);
            await _context.SaveChangesAsync();

            var isUrgent = !item.IsSubmitted && item.DueAt <= DateTime.Now.AddHours(48);

            return Ok(new
            {
                success = true,
                id = item.Id,
                title = item.Title,
                courseCode = item.CourseCode,
                colorToken = item.ColorToken,
                category = item.Category,
                weightPercent = item.WeightPercent,
                notes = item.Notes ?? "",
                dueLabel = item.DueAt.Date == DateTime.Today
                    ? $"Today · {item.DueAt:hh:mm tt}"
                    : item.DueAt.ToString("ddd, MMM dd · hh:mm tt"),
                isUrgent
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleSubmittedAssignment(int id)
        {
            var userId = _userManager.GetUserId(User);
            var item = await _context.Assignments
                .FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId);

            if (item == null)
                return NotFound();

            item.IsSubmitted = !item.IsSubmitted;
            await _context.SaveChangesAsync();

            return Ok(new { success = true, isSubmitted = item.IsSubmitted });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAssignment(int id)
        {
            var userId = _userManager.GetUserId(User);
            var item = await _context.Assignments
                .FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId);

            if (item == null)
                return NotFound();

            _context.Assignments.Remove(item);
            await _context.SaveChangesAsync();

            return Ok(new { success = true });
        }

        public record CreateAssignmentRequest(
            string Title,
            string? CourseCode,
            string? ColorToken,
            string? Category,
            int WeightPercent,
            DateTime? DueAt,
            string? Notes
        );
    }
}