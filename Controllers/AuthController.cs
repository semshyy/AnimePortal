using AnimePortal.DTOs;
using AnimePortal.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AnimePortal.Controllers
{
    public class AuthController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, IHttpContextAccessor httpContextAccessor = null)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _httpContextAccessor = httpContextAccessor;
        }

        // Register GET
        public IActionResult Register()
        {
            return View();
        }

        // Register POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterDto registerDto)
        {
            if (!ModelState.IsValid)
                return View(registerDto); // inputları geri göndər

            var appUser = new AppUser
            {
                Name = registerDto.Name,
                Surname = registerDto.Surname,
                Email = registerDto.Email,
                UserName = registerDto.Email
            };

            var result = await _userManager.CreateAsync(appUser, registerDto.Password);

            if (result.Succeeded)
            {
                // Register sonrası avtomatik login
                await _signInManager.SignInAsync(appUser, isPersistent: false);

                // İstəyə görə dashboard yönləndirməsi
                return RedirectToAction("Login", "Auth");
                // əgər login səhifəsinə getmək istəyirsənsə:
                // return RedirectToAction("Login", "Auth");
            }

            // Əgər register səhvdirsə, error-ları ModelState-ə əlavə et
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return View(registerDto);
        }

        // Login GET
        public IActionResult Login()
        {
            return View(); // Views/Auth/Login.cshtml olmalıdır
        }

        // Login POST with lockout handling
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            if (!ModelState.IsValid)
                return View(loginDto);

            var user = await _userManager.FindByEmailAsync(loginDto.Email);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Email or password is incorrect");
                return View(loginDto);
            }

            // Check if user is locked out
            if (await _userManager.IsLockedOutAsync(user))
            {
                var lockoutEnd = await _userManager.GetLockoutEndDateAsync(user);
                ViewBag.LockoutEnd = lockoutEnd;
                return View(loginDto);
            }

            var result = await _signInManager.PasswordSignInAsync(
                user,
                loginDto.Password,
                loginDto.RememberMe,
                lockoutOnFailure: true
            );

            if (result.Succeeded)
            {
                var controller = _httpContextAccessor.HttpContext.Request.Query["c"];
                var action = _httpContextAccessor.HttpContext.Request.Query["a"];
                var id = _httpContextAccessor.HttpContext.Request.Query["i"];
                if (!string.IsNullOrEmpty(controller) )
                {
                    return RedirectToAction(action,controller,new {id=id});
                }
                return RedirectToAction("Index", "Home");
            }

                

            if (result.IsLockedOut)
            {
                var lockoutEnd = await _userManager.GetLockoutEndDateAsync(user);
                ViewBag.LockoutEnd = lockoutEnd;
                return View(loginDto);
            }

            ModelState.AddModelError(string.Empty, "Email or password is incorrect");
            return View(loginDto);
        }

        // Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login", "Auth");
        }
    }
}
