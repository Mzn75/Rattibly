using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rattibly.Data;
using Rattibly.Models;

namespace Rattibly.Controllers
{
    [Authorize]
    [Route("Projects")]
    public class ProjectsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public ProjectsController(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet("")]
        [HttpGet("Index")]
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            ViewBag.Courses = await _context.Courses
                .Where(c => c.UserId == userId)
                .OrderBy(c => c.Code)
                .ToListAsync();

            var projects = await _context.Projects
                .Where(p => p.UserId == userId)
                .Include(p => p.Milestones.OrderBy(m => m.SortOrder).ThenBy(m => m.Id))
                .OrderBy(p => p.IsCompleted)
                .ThenByDescending(p => p.IsPinned)
                .ThenBy(p => p.DueDate ?? DateTime.MaxValue)
                .ThenByDescending(p => p.CreatedAt)
                .ToListAsync();

            return View(projects);
        }

        [HttpPost("CreateProject")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateProject([FromBody] CreateProjectRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Title))
                return BadRequest(new { success = false, message = "Project title is required." });

            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            if (request.IsPinned)
            {
                var existingPinned = await _context.Projects
                    .Where(p => p.UserId == userId && p.IsPinned)
                    .ToListAsync();
                foreach (var p in existingPinned)
                    p.IsPinned = false;
            }

            var milestones = (request.Milestones ?? new List<string>())
                .Where(m => !string.IsNullOrWhiteSpace(m))
                .Select((m, idx) => new ProjectMilestone
                {
                    Title = m.Trim().Length > 180 ? m.Trim()[..180] : m.Trim(),
                    SortOrder = idx
                })
                .ToList();

            var project = new ProjectItem
            {
                UserId = userId,
                Title = request.Title.Trim(),
                CourseCode = string.IsNullOrWhiteSpace(request.CourseCode) ? "General" : request.CourseCode.Trim(),
                ColorToken = string.IsNullOrWhiteSpace(request.ColorToken) ? "--sn-primary" : request.ColorToken.Trim(),
                TeamLabel = string.IsNullOrWhiteSpace(request.TeamLabel) ? null : request.TeamLabel.Trim(),
                Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
                DueDate = request.DueDate,
                IsPinned = request.IsPinned,
                CreatedAt = DateTime.UtcNow,
                Milestones = milestones
            };

            _context.Projects.Add(project);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                id = project.Id,
                title = project.Title,
                courseCode = project.CourseCode,
                colorToken = project.ColorToken,
                teamLabel = project.TeamLabel ?? "Solo Project",
                description = project.Description ?? "",
                dueLabel = project.DueDate.HasValue
                    ? project.DueDate.Value.ToString("MMM dd, yyyy")
                    : "No deadline",
                isPinned = project.IsPinned,
                isCompleted = project.IsCompleted,
                milestones = project.Milestones.Select(m => new
                {
                    id = m.Id,
                    title = m.Title,
                    isCompleted = m.IsCompleted
                })
            });
        }

        [HttpPost("AddMilestone")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddMilestone([FromBody] AddMilestoneRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Title))
                return BadRequest(new { success = false, message = "Milestone title is required." });

            var userId = _userManager.GetUserId(User);
            var project = await _context.Projects
                .Include(p => p.Milestones)
                .FirstOrDefaultAsync(p => p.Id == request.ProjectId && p.UserId == userId);

            if (project == null)
                return NotFound();

            var milestone = new ProjectMilestone
            {
                ProjectItemId = project.Id,
                Title = request.Title.Trim(),
                SortOrder = project.Milestones.Count
            };

            _context.ProjectMilestones.Add(milestone);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                id = milestone.Id,
                title = milestone.Title,
                isCompleted = milestone.IsCompleted
            });
        }

        [HttpPost("ToggleMilestone")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleMilestone(int id)
        {
            var userId = _userManager.GetUserId(User);
            var milestone = await _context.ProjectMilestones
                .Include(m => m.ProjectItem)
                .FirstOrDefaultAsync(m => m.Id == id && m.ProjectItem != null && m.ProjectItem.UserId == userId);

            if (milestone == null)
                return NotFound();

            milestone.IsCompleted = !milestone.IsCompleted;
            await _context.SaveChangesAsync();

            return Ok(new { success = true, isCompleted = milestone.IsCompleted });
        }

        [HttpPost("DeleteMilestone")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteMilestone(int id)
        {
            var userId = _userManager.GetUserId(User);
            var milestone = await _context.ProjectMilestones
                .Include(m => m.ProjectItem)
                .FirstOrDefaultAsync(m => m.Id == id && m.ProjectItem != null && m.ProjectItem.UserId == userId);

            if (milestone == null)
                return NotFound();

            _context.ProjectMilestones.Remove(milestone);
            await _context.SaveChangesAsync();

            return Ok(new { success = true });
        }

        [HttpPost("TogglePin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TogglePin(int id)
        {
            var userId = _userManager.GetUserId(User);
            var project = await _context.Projects
                .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);

            if (project == null)
                return NotFound();

            var newPinnedState = !project.IsPinned;
            if (newPinnedState)
            {
                var others = await _context.Projects
                    .Where(p => p.UserId == userId && p.Id != id && p.IsPinned)
                    .ToListAsync();
                foreach (var other in others)
                    other.IsPinned = false;
            }

            project.IsPinned = newPinnedState;
            await _context.SaveChangesAsync();

            return Ok(new { success = true, isPinned = project.IsPinned });
        }

        [HttpPost("ToggleComplete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleComplete(int id)
        {
            var userId = _userManager.GetUserId(User);
            var project = await _context.Projects
                .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);

            if (project == null)
                return NotFound();

            project.IsCompleted = !project.IsCompleted;
            await _context.SaveChangesAsync();

            return Ok(new { success = true, isCompleted = project.IsCompleted });
        }

        [HttpPost("DeleteProject")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteProject(int id)
        {
            var userId = _userManager.GetUserId(User);
            var project = await _context.Projects
                .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);

            if (project == null)
                return NotFound();

            _context.Projects.Remove(project);
            await _context.SaveChangesAsync();

            return Ok(new { success = true });
        }

        public record CreateProjectRequest(
            string Title,
            string? CourseCode,
            string? ColorToken,
            DateTime? DueDate,
            string? TeamLabel,
            string? Description,
            bool IsPinned,
            List<string>? Milestones
        );

        public record AddMilestoneRequest(int ProjectId, string Title);
    }
}
