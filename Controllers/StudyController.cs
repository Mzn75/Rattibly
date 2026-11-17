using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rattibly.Data;
using Rattibly.Models;

namespace Rattibly.Controllers
{
    [Authorize]
    public class StudyController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public StudyController(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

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

        [HttpGet]
        public async Task<IActionResult> ToDo()
        {
            var userId = _userManager.GetUserId(User);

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
        public async Task<IActionResult> Create([FromBody] CreateTodoRequest request)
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
        public async Task<IActionResult> Toggle(int id)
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
        public async Task<IActionResult> Delete(int id)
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
    }
}