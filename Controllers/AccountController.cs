using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Rattibly.Models;

namespace Rattibly.Controllers
{
    public class AccountController : Controller
    {
        // Manages user accounts in the database
        private readonly UserManager<AppUser> _userManager;
        // handles authentication sessions
        private readonly SignInManager<AppUser> _signInManager;

        // Initializes the controller with ASP.NET Core Identity services
        public AccountController( UserManager<AppUser> userManager, SignInManager<AppUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // Register page: GET Request
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register()
        {
            // If user is authenticated redirect them to Home/Index
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            return View();
        }

        // Register page: POST Request
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Initialize new user
            var user = new AppUser
            {
                UserName = model.Email,
                Email = model.Email,
                FullName = model.FullName.Trim(),
                AcademicTrack = string.IsNullOrWhiteSpace(model.AcademicTrack)
                    ? null
                    : model.AcademicTrack.Trim()
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            // If registration succeeded redirect user to Home/Index
            if (result.Succeeded)
            {
                await _signInManager.SignInAsync(user, isPersistent: false);
                return RedirectToAction("Index", "Home");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            foreach (var error in result.Errors)
            {
                if (error.Code.Contains("Email", StringComparison.OrdinalIgnoreCase) ||
                    error.Code.Contains("UserName", StringComparison.OrdinalIgnoreCase))
                {
                    ModelState.AddModelError(nameof(model.Email), error.Description);
                }
                else if (error.Code.Contains("Password", StringComparison.OrdinalIgnoreCase))
                {
                    ModelState.AddModelError(nameof(model.Password), error.Description);
                }
                else
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            return View(model);
        }

        // SignIn page: GET Request
        [HttpGet]
        [AllowAnonymous]
        public IActionResult SignIn(string? returnUrl = null)
        {
            // If user is authenticated redirect them to Home/Index
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            // Record ReturnUrl
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        // SignIn: POST Request
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SignIn(LoginViewModel model, string? returnUrl = null)
        {
            // Record ReturnUrl
            ViewData["ReturnUrl"] = returnUrl;
            // Check if the header is AJAX to return a JSON instead of a full view
            bool isAjax = Request.Headers["X-Requested-With"] == "XMLHttpRequest";

            if (!ModelState.IsValid)
            {
                if (isAjax)
                {
                    var fieldErrors = ModelState
                        .Where(x => x.Value?.Errors.Count > 0)
                        .ToDictionary(
                            k => k.Key,
                            v => v.Value!.Errors.Select(e => e.ErrorMessage).FirstOrDefault() ?? "Invalid value."
                        );

                    return BadRequest(new { success = false, message = "Please check your credentials.", fieldErrors });
                }

                return View("SignIn", model);
            }

            var result = await _signInManager.PasswordSignInAsync(
                model.Email,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: false);

            if (result.Succeeded)
            {
                var targetUrl = (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)) ? returnUrl : Url.Action("Index", "Home") ?? "/Index";

                if (isAjax)
                    return Ok(new { success = true, redirectUrl = targetUrl });

                return Redirect(targetUrl);
            }

            if (isAjax)
                return Unauthorized(new {success = false});

            ModelState.AddModelError(string.Empty, "Invalid email or password.");
            return View("SignIn", model);
        }

        // LogOut: POST Request
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}
