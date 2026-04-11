using AnimePortal.Data;
using AnimePortal.Models;
using AnimePortal.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnimePortal.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProfileController : Controller
    {
        private readonly SignInManager<AppUser> _signInManager;
        private readonly AppDbContext _context;
        private readonly UserManager<AppUser> _userManager;
        private readonly IWebHostEnvironment _env;
        public ProfileController(SignInManager<AppUser> signInManager, AppDbContext context, UserManager<AppUser> userManager, IWebHostEnvironment env)
        {
            _signInManager = signInManager;
            _context = context;
            _userManager = userManager;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var user = await _userManager.Users
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null) return NotFound();

            var model = new UserProfileViewModel
            {
                User = user,
                Name = user.Name,
                Surname = user.Surname,
                Email = user.Email,
                AvatarUrl = user.AvatarUrl
            };

            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> Edit()
        {
            var userId = _userManager.GetUserId(User);

            var user = await _userManager.Users
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null) return NotFound();

            var model = new UserProfileViewModel
            {
                User = user,
                Name = user.Name,
                Surname = user.Surname,
                Email = user.Email,
                AvatarUrl = user.AvatarUrl
            };

            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(UserProfileViewModel model)
        {
            var userId = _userManager.GetUserId(User);

            var user = await _userManager.Users
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null) return NotFound();

            ModelState.Remove("Email");

            ModelState.Remove("User");

            

            if (ModelState.IsValid)
            {
                user.Name = model.Name;
                user.Surname = model.Surname;
                user.AvatarUrl = model.AvatarUrl;
                


                var result = await _userManager.UpdateAsync(user);
                if (result.Succeeded)
                {
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }

            return View(model);
        }
    }
}
