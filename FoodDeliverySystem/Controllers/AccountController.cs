using GlobalEntityLayer.Models;
using GlobalEntityLayer.ViewModels.AccountViewModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FoodDeliverySystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterVM registermodel)
        {
            if (!ModelState.IsValid)
                return View(registermodel);

            try
            {
                var user = new ApplicationUser
                {
                    UserName = registermodel.Email,
                    Email = registermodel.Email
                };

                var result = await _userManager.CreateAsync(user, registermodel.Password);

                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "Customer");
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToAction("Index", "Home");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while registering. Please try again later.");

            }

            return View(registermodel);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View(new LoginVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginVM loginmodel)
        {
            if (!ModelState.IsValid)
                return View(loginmodel);

            try
            {
                var result = await _signInManager.PasswordSignInAsync(loginmodel.Email, loginmodel.Password, loginmodel.RememberMe, lockoutOnFailure: false);

                if (result.Succeeded)
                {
                    var user = await _userManager.FindByEmailAsync(loginmodel.Email);
                    if (user != null)
                    {
                        if (await _userManager.IsInRoleAsync(user, "Admin"))
                            return RedirectToAction("Index", "Admin");

                        if (await _userManager.IsInRoleAsync(user, "Restaurant"))
                            return RedirectToAction("Dashboard", "Restaurant");

                        if (await _userManager.IsInRoleAsync(user, "Driver"))
                            return RedirectToAction("Index", "Driver");

                      
                        return RedirectToAction("Index", "Home");
                    }
                }

                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "An error occurred during login. Please try again later.");
            }

            return View(loginmodel);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            try
            {
                await _signInManager.SignOutAsync();
            }
            catch (Exception ex)
            {
            
                TempData["Error"] = "An error occurred during logout.";
            }

            return RedirectToAction("Login", "Account");
        }
    }
}
