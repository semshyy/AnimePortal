using AnimePortal.Areas.Admin.ViewModels;
using AnimePortal.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace AnimePortal.Areas.Admin.Controllers
{
    [Area("Admin")]
  
    public class UserController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        
        public UserController(UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public IActionResult Index()
        {
            var users = _userManager.Users.ToList(); 
            var roles = _roleManager.Roles.ToList(); 

            return View(users); 
        }
        [HttpGet]
        public async Task<IActionResult> AddRole(string id)
        {
            
            var user=await _userManager.FindByIdAsync(id);
            var userrole= await _userManager.GetRolesAsync(user);
            ViewBag.roles = _roleManager.Roles.
                Select(x => x.Name).
                Except(userrole).ToList();
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddRole(string id, string role)
        {
            if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(role))
            {
                ModelState.AddModelError("", "User or Role cannot be empty.");
                return RedirectToAction("Index"); // və ya form səhifəsinə geri dön
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                ModelState.AddModelError("", "User not found.");
                return RedirectToAction("Index"); // user tapılmasa geri dön
            }

            // Check if user already has the role
            if (await _userManager.IsInRoleAsync(user, role))
            {
                ModelState.AddModelError("", "User already has this role.");
                return RedirectToAction("Index");
            }

            var result = await _userManager.AddToRoleAsync(user, role);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
                return RedirectToAction("Index"); // və ya səhifəni yenidən göstər
            }

            return RedirectToAction("Index"); // uğurlu əlavə sonra Index page-ə yönləndir
        }
        [HttpGet]
        public async Task<IActionResult> EditRole(string id)
        {
            var user=await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound();
            var roles = await  _userManager.GetRolesAsync(user);
            
            UserRoleVM userRoleVM = new()
            {
                User = user,
                Roles = roles
            };
            
           
            return View(userRoleVM);


        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveRole(string userId, string role)
        {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(role))
                return View("~/Views/Shared/404.cshtml");

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return View("~/Views/Shared/404.cshtml");

            if (!await _userManager.IsInRoleAsync(user, role))
                return RedirectToAction(nameof(Index));

            await _userManager.RemoveFromRoleAsync(user, role);

            return RedirectToAction(nameof(Index));
        }



    }
}
