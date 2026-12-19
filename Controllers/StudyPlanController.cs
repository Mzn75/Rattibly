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
                title = block.Title,
                courseCode = block.CourseCode,
                colorToken = block.ColorToken,
                dayOfWeekIndex = block.DayOfWeekIndex,
                startTime = block.StartTime,
                endTime = block.EndTime,
                blockType = block.BlockType,
                locationOrNotes = block.LocationOrNotes ?? "",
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
            var block = await _context.StudyBlocks
                .FirstOrDefaultAsync(b => b.Id == request.Id && b.UserId == userId);

            if (block == null)
                return NotFound();

            var allowed = new[] { "ToStudy", "InProgress", "Done" };
            block.Status = allowed.Contains(request.Status) ? request.Status : "ToStudy";

            await _context.SaveChangesAsync();

            return Ok(new { success = true, status = block.Status });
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

        public record UpdateBlockStatusRequest(int Id, string Status);
    }
}
