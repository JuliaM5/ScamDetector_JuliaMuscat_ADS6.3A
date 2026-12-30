using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ScamChecker_JuliaMuscat_ADS6._3A.Models.ViewModels;

namespace ScamChecker_JuliaMuscat_ADS6._3A.Controllers
{
    public class AccountController : Controller
    {
        SignInManager<IdentityUser> signInManager;
        public AccountController(SignInManager<IdentityUser> signInManager)
        {
            this.signInManager = signInManager;
        }

        // Show the sign-in page
        [HttpGet]
        public IActionResult Login(string? returnUrl)
        {
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        // Check the username and password
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // The last value locks the account for a while after too many wrong passwords
            var result = await signInManager.PasswordSignInAsync(model.Username, model.Password, false, true);
            if (!result.Succeeded)
            {
                // Same message for both, so it doesn't reveal which usernames exist
                ModelState.AddModelError("", "The username or password is incorrect.");
                return View(model);
            }

            // Only go back to pages on our own site
            if (Url.IsLocalUrl(model.ReturnUrl))
                return Redirect(model.ReturnUrl!);

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }
    }
}
