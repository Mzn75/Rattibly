using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Rattibly.Models;

namespace Rattibly.Controllers
{
    [Authorize]
    [Route("Settings")]
    public class SettingsController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;

        public SettingsController(
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [HttpGet("")]
        [HttpGet("Index")]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("SignIn", "Account");

            var vm = new SettingsViewModel
            {
                Email = user.Email ?? "",
                FullName = user.FullName,
                WeeklyStudyGoalHours = user.WeeklyStudyGoalHours > 0 ? user.WeeklyStudyGoalHours : 20,
                GpaScale = user.GpaScale is "4.0" or "5.0" or "100" ? user.GpaScale : "4.0",
                DefaultTimerMinutes = user.DefaultTimerMinutes > 0 ? user.DefaultTimerMinutes : 25,
                EmailRemindersEnabled = user.EmailRemindersEnabled
            };

            return View(vm);
        }

        [HttpPost("UpdatePreferences")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdatePreferences([FromBody] UpdatePreferencesRequest request)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            user.WeeklyStudyGoalHours = Math.Clamp(request.WeeklyStudyGoalHours, 1, 120);
            user.GpaScale = request.GpaScale is "4.0" or "5.0" or "100" ? request.GpaScale : "4.0";
            user.DefaultTimerMinutes = Math.Clamp(request.DefaultTimerMinutes, 5, 180);
            user.EmailRemindersEnabled = request.EmailRemindersEnabled;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                var err = result.Errors.FirstOrDefault()?.Description ?? "Could not save preferences.";
                return BadRequest(new { success = false, message = err });
            }

            return Ok(new
            {
                success = true,
                weeklyStudyGoalHours = user.WeeklyStudyGoalHours,
                gpaScale = user.GpaScale,
                defaultTimerMinutes = user.DefaultTimerMinutes,
                emailRemindersEnabled = user.EmailRemindersEnabled
            });
        }

        [HttpPost("ChangePassword")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.CurrentPassword) ||
                string.IsNullOrWhiteSpace(request.NewPassword))
            {
                return BadRequest(new { success = false, message = "Please fill in all password fields." });
            }

            if (request.NewPassword != request.ConfirmPassword)
            {
                return BadRequest(new { success = false, message = "New passwords do not match." });
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            var result = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
            if (!result.Succeeded)
            {
                var err = result.Errors.FirstOrDefault()?.Description ?? "Could not change password.";
                return BadRequest(new { success = false, message = err });
            }

            await _signInManager.RefreshSignInAsync(user);
            return Ok(new { success = true });
        }

        public record UpdatePreferencesRequest(
            int WeeklyStudyGoalHours,
            string GpaScale,
            int DefaultTimerMinutes,
            bool EmailRemindersEnabled
        );

        public record ChangePasswordRequest(
            string CurrentPassword,
            string NewPassword,
            string ConfirmPassword
        );
    }
}
