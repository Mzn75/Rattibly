using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rattibly.Data;
using Rattibly.Models;

namespace Rattibly.Controllers
{
    [Authorize]
    public class StudyLogController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public StudyLogController(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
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
    }
}