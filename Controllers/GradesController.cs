using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rattibly.Data;
using Rattibly.Models;

namespace Rattibly.Controllers
{
    [Authorize]
    [Route("Grades")]
    public class GradesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public GradesController(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet("")]
        [HttpGet("Index")]
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var user = await _userManager.GetUserAsync(User);

            ViewBag.Courses = await _context.Courses
                .Where(c => c.UserId == userId)
                .OrderBy(c => c.Code)
                .ToListAsync();

            ViewBag.GpaScale = NormalizeScale(user?.GpaScale);

            var grades = await _context.GradeItems
                .Where(g => g.UserId == userId)
                .OrderBy(g => g.CourseCode)
                .ToListAsync();

            return View(grades);
        }

        [HttpPost("SaveGrade")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveGrade([FromBody] SaveGradeRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.CourseCode) || string.IsNullOrWhiteSpace(request.CourseName))
                return BadRequest(new { success = false, message = "Course code and name are required." });

            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            GradeItem? item = null;
            bool isUpdate = false;

            if (request.Id.HasValue && request.Id.Value > 0)
            {
                item = await _context.GradeItems
                    .FirstOrDefaultAsync(g => g.Id == request.Id.Value && g.UserId == userId);

                if (item == null)
                    return NotFound();

                isUpdate = true;
            }
            else
            {
                item = new GradeItem { UserId = userId };
                _context.GradeItems.Add(item);
            }

            item.CourseCode = request.CourseCode.Trim().ToUpperInvariant();
            item.CourseName = request.CourseName.Trim();
            item.ColorToken = string.IsNullOrWhiteSpace(request.ColorToken) ? "--sn-primary" : request.ColorToken.Trim();
            item.CreditHours = Math.Clamp(request.CreditHours, 0, 12);
            item.CurrentPercent = Math.Round(Math.Clamp(request.CurrentPercent, 0, 100), 1);
            item.CompletedWeight = Math.Round(Math.Clamp(request.CompletedWeight, 0, 100), 1);
            item.TargetPercent = Math.Round(Math.Clamp(request.TargetPercent, 0, 100), 1);
            item.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                isUpdate,
                id = item.Id,
                courseCode = item.CourseCode,
                courseName = item.CourseName,
                colorToken = item.ColorToken,
                creditHours = item.CreditHours,
                currentPercent = item.CurrentPercent,
                completedWeight = item.CompletedWeight,
                targetPercent = item.TargetPercent
            });
        }

        [HttpPost("UpdateScale")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateScale([FromBody] UpdateScaleRequest request)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            user.GpaScale = NormalizeScale(request.Scale);
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
                return BadRequest(new { success = false, message = "Could not update GPA scale." });

            return Ok(new { success = true, scale = user.GpaScale });
        }

        [HttpPost("DeleteGrade")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteGrade(int id)
        {
            var userId = _userManager.GetUserId(User);
            var item = await _context.GradeItems
                .FirstOrDefaultAsync(g => g.Id == id && g.UserId == userId);

            if (item == null)
                return NotFound();

            _context.GradeItems.Remove(item);
            await _context.SaveChangesAsync();

            return Ok(new { success = true });
        }

        private static string NormalizeScale(string? scale) =>
            scale is "4.0" or "5.0" or "100" ? scale : "4.0";

        public record SaveGradeRequest(
            int? Id,
            string CourseCode,
            string CourseName,
            string? ColorToken,
            int CreditHours,
            double CurrentPercent,
            double CompletedWeight,
            double TargetPercent
        );

        public record UpdateScaleRequest(string Scale);
    }
}
