using AnimePortal.Data;
using AnimePortal.Models;
using AnimePortal.ViewModels;

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnimePortal.Controllers
{
    public class LoginController : Controller
    {
        private readonly SignInManager<AppUser> _signInManager;
        private readonly AppDbContext _context;
        private readonly UserManager<AppUser> _userManager;
        private readonly EmailService _emailService;
        public LoginController(SignInManager<AppUser> signInManager, AppDbContext context, UserManager<AppUser> userManager, EmailService emailService)
        {
            _signInManager = signInManager;
            _context = context;
            _userManager = userManager;
            _emailService = emailService;
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginVM model)
        {
            if (!ModelState.IsValid) return View(model);

            // PasswordSignInAsync checks the email (as username) and password
            var result = await _signInManager.PasswordSignInAsync(
                model.Email,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: false);

            if (result.Succeeded)
            {
                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError("", "Invalid login attempt.");
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> ForgotPassword(string email) // async və Task əlavə etdik
        {
            var user = await _userManager.FindByEmailAsync(email); // Identity istifadə etdiyin üçün belə daha yaxşıdır

            if (user == null)
            {
                ViewBag.Message = "İstifadəçi tapılmadı.";
                return View();
            }

            // 6 rəqəmli təsadüfi kod yaradırıq
            Random rand = new Random();
            string resetCode = rand.Next(100000, 999999).ToString();

            // Kodu və email-i Session-da saxlayırıq
            HttpContext.Session.SetString("ResetCode", resetCode);
            HttpContext.Session.SetString("ResetEmail", email);

            // --- EMAIL GÖNDƏRMƏ HİSSƏSİ ---
            string subject = "Password Reset Code";
            string message = $@"
            <div style='font-family: Arial, sans-serif; border: 1px solid #eee; padding: 20px;'>
                <h2>Password Reset Request</h2>
                <p>Your confirmation code is as follows:</p>
                <h1 style='color: #007bff;'>{resetCode}</h1>
                <p>This code is valid for 10 minutes.</p>
            </div>";

            try
            {
                await _emailService.SendEmailAsync(email, subject, message);
            }
            catch (Exception ex)
            {
                // Email getməsə xətanı görək
                ViewBag.Message = "An error occurred while sending the email.";
                return View();
            }
            // ------------------------------

            return RedirectToAction("VerifyCode");
        }
        [HttpGet]
        public IActionResult VerifyCode() => View();

        [HttpPost]
        public IActionResult VerifyCode(string code)
        {
            string savedCode = HttpContext.Session.GetString("ResetCode");

            if (savedCode != null && savedCode == code)
            {
                // Kod düzdürsə, şifrə dəyişməyə icazə veririk
                return RedirectToAction("ResetPassword");
            }

            ViewBag.Error = "Wrong PIN !.";
            return View();
        }
        [HttpGet]
        public IActionResult ResetPassword()
        {
            // Session-da email yoxdursa, birbaşa bu səhifəyə girə bilməsin
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("ResetEmail")))
                return RedirectToAction("ForgotPassword");

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(string newPassword)
        {
            string email = HttpContext.Session.GetString("ResetEmail");

            // İstifadəçini tapırıq
            var user = await _userManager.FindByEmailAsync(email);

            if (user != null)
            {
                // 1. Şifrəni Identity-nin öz qaydaları ilə şifrələyirik (Hash edirik)
                user.PasswordHash = _userManager.PasswordHasher.HashPassword(user, newPassword);

                // 2. İstifadəçini yeniləyirik
                var result = await _userManager.UpdateAsync(user);

                if (result.Succeeded)
                {
                    // Session-ı təmizləyirik
                    HttpContext.Session.Remove("ResetCode");
                    HttpContext.Session.Remove("ResetEmail");

                    return RedirectToAction("Login");
                }

                // Əgər nəsə xəta olsa (məsələn, şifrə çox sadədirsə) xətaları göstəririk
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }

            return View();
        }
    }
}