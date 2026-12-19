using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rattibly.Data;
using Rattibly.Models;

namespace Rattibly.Controllers
{
    [Authorize]
    [Route("StudyPlan")]
    public class StudyPlanController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public StudyPlanController(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet("")]
        [HttpGet("Index")]
        [HttpGet("/Study/StudyPlan")]
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            ViewBag.Courses = await _context.Courses
                .Where(c => c.UserId == userId)
                .OrderBy(c => c.Code)
                .ToListAsync();

            var blocks = await _context.StudyBlocks
                .Where(b => b.UserId == userId)
                .OrderBy(b => b.DayOfWeekIndex)
                .ThenBy(b => b.StartTime)
                .ToListAsync();

            var todos = await _context.TodoItems
                .Where(t => t.UserId == userId)
                .ToListAsync();

            var assignments = await _context.Assignments
                .Where(a => a.UserId == userId)
                .ToListAsync();

            var shortDays = new[] { "Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat" };
            var kanbanCards = new List<KanbanCardViewModel>();

            // 1. Study Blocks
            kanbanCards.AddRange(blocks.Select(b => new KanbanCardViewModel
            {
                Id = b.Id,
                SourceType = "StudyBlock",
                Title = b.Title,
                CourseCode = b.CourseCode,
                ColorToken = b.ColorToken,
                MetaLabel = $"{shortDays[b.DayOfWeekIndex]} · {b.StartTime}",
                BadgeText = b.BlockType,
                Status = string.IsNullOrWhiteSpace(b.Status) ? "ToStudy" : b.Status,
                DayOfWeekIndex = b.DayOfWeekIndex
            }));

            // 2. To-Do Items
            kanbanCards.AddRange(todos.Select(t => new KanbanCardViewModel
            {
                Id = t.Id,
                SourceType = "Todo",
                Title = t.Title,
                CourseCode = string.IsNullOrWhiteSpace(t.CourseCode) ? "General" : t.CourseCode,
                ColorToken = string.IsNullOrWhiteSpace(t.ColorToken) ? "--sn-primary" : t.ColorToken,
                MetaLabel = t.DueDate.HasValue ? t.DueDate.Value.ToString("MMM dd") : "No due date",
                BadgeText = "To-Do",
                Status = t.IsCompleted ? "Done" : "ToStudy"
            }));

            // 3. Assignments
            kanbanCards.AddRange(assignments.Select(a => new KanbanCardViewModel
            {
                Id = a.Id,
                SourceType = "Assignment",
                Title = a.Title,
                CourseCode = string.IsNullOrWhiteSpace(a.CourseCode) ? "General" : a.CourseCode,
                ColorToken = string.IsNullOrWhiteSpace(a.ColorToken) ? "--sn-primary" : a.ColorToken,
                MetaLabel = a.DueAt.ToString("MMM dd"),
                BadgeText = string.IsNullOrWhiteSpace(a.Category) ? "Assignment" : a.Category,
                Status = a.IsSubmitted ? "Done" : "ToStudy"
            }));

            var projects = await _context.Projects
                .Where(p => p.UserId == userId)
                .ToListAsync();

            kanbanCards.AddRange(projects.Select(p => new KanbanCardViewModel
            {
                Id = p.Id,
                SourceType = "Project",
                Title = p.Title,
                CourseCode = string.IsNullOrWhiteSpace(p.CourseCode) ? "General" : p.CourseCode,
                ColorToken = string.IsNullOrWhiteSpace(p.ColorToken) ? "--sn-primary" : p.ColorToken,
                MetaLabel = p.DueDate.HasValue ? p.DueDate.Value.ToString("MMM dd") : "No due date",
                BadgeText = "Project",
                Status = p.IsCompleted ? "Done" : "ToStudy"
            }));

            ViewBag.KanbanCards = kanbanCards;

            return View(blocks);
        }

        [HttpPost("CreateBlock")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateBlock([FromBody] CreateStudyBlockRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Title))
                return BadRequest(new { success = false, message = "Block title is required." });

            if (!TimeSpan.TryParse(request.StartTime, out var start) ||
                !TimeSpan.TryParse(request.EndTime, out var end))
            {
                return BadRequest(new { success = false, message = "Please provide valid start and end times." });
            }

            if (end <= start)
                return BadRequest(new { success = false, message = "End time must be after start time." });

            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var block = new StudyBlock
            {
                UserId = userId,
                Title = request.Title.Trim(),
                CourseCode = string.IsNullOrWhiteSpace(request.CourseCode) ? "General" : request.CourseCode.Trim(),
                ColorToken = string.IsNullOrWhiteSpace(request.ColorToken) ? "--sn-primary" : request.ColorToken.Trim(),
                DayOfWeekIndex = Math.Clamp(request.DayOfWeekIndex, 0, 6),
                StartTime = start.ToString(@"hh\:mm"),
                EndTime = end.ToString(@"hh\:mm"),
                BlockType = string.IsNullOrWhiteSpace(request.BlockType) ? "Study" : request.BlockType.Trim(),
                LocationOrNotes = string.IsNullOrWhiteSpace(request.LocationOrNotes) ? null : request.LocationOrNotes.Trim(),
                Status = "ToStudy",
                CreatedAt = DateTime.UtcNow
            };

            _context.StudyBlocks.Add(block);
            await _context.SaveChangesAsync();

            var durationMinutes = (int)Math.Round((end - start).TotalMinutes);

            return Ok(new
            {
                success = true,
                id = block.Id,
                sourceType = "StudyBlock",
                title = block.Title,
                courseCode = block.CourseCode,
                colorToken = block.ColorToken,
                dayOfWeekIndex = block.DayOfWeekIndex,
                startTime = block.StartTime,
                endTime = block.EndTime,
                blockType = block.BlockType,
                locationOrNotes = block.LocationOrNotes ?? "",
                status = block.Status,
                durationMinutes
            });
        }

        [HttpPost("DeleteBlock")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteBlock(int id)
        {
            var userId = _userManager.GetUserId(User);
            var block = await _context.StudyBlocks
                .FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);

            if (block == null)
                return NotFound();

            _context.StudyBlocks.Remove(block);
            await _context.SaveChangesAsync();

            return Ok(new { success = true });
        }

        [HttpPost("UpdateStatus")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus([FromBody] UpdateBlockStatusRequest request)
        {
            var userId = _userManager.GetUserId(User);
            var allowed = new[] { "ToStudy", "InProgress", "Done" };
            var newStatus = allowed.Contains(request.Status) ? request.Status : "ToStudy";

            switch (request.SourceType)
            {
                case "Todo":
                    var todo = await _context.TodoItems
                        .FirstOrDefaultAsync(t => t.Id == request.Id && t.UserId == userId);
                    if (todo == null) return NotFound();
                    todo.IsCompleted = (newStatus == "Done");
                    break;

                case "Assignment":
                    var assignment = await _context.Assignments
                        .FirstOrDefaultAsync(a => a.Id == request.Id && a.UserId == userId);
                    if (assignment == null) return NotFound();
                    assignment.IsSubmitted = (newStatus == "Done");
                    break;

                case "Project":
                    var project = await _context.Projects
                        .FirstOrDefaultAsync(p => p.Id == request.Id && p.UserId == userId);
                    if (project == null) return NotFound();
                    project.IsCompleted = (newStatus == "Done");
                    break;

                default: // StudyBlock
                    var block = await _context.StudyBlocks
                        .FirstOrDefaultAsync(b => b.Id == request.Id && b.UserId == userId);
                    if (block == null) return NotFound();
                    block.Status = newStatus;
                    break;
            }

            await _context.SaveChangesAsync();

            return Ok(new { success = true, status = newStatus });
        }

        public record CreateStudyBlockRequest(
            string Title,
            string? CourseCode,
            string? ColorToken,
            int DayOfWeekIndex,
            string StartTime,
            string EndTime,
            string? BlockType,
            string? LocationOrNotes
        );

        public record UpdateBlockStatusRequest(int Id, string Status, string SourceType = "StudyBlock");
    }
}