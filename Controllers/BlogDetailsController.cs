using AnimePortal.Data;
using AnimePortal.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace AnimePortal.Controllers
{
    [Route("BlogDetails")]
    public class BlogDetailsController : Controller

    {
        private readonly AppDbContext _context;

        public BlogDetailsController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet("Details/{id}")]
        public async Task<IActionResult> Details(int? id)
        {

            if (id == null) return NotFound();
            // 1. Bloqu və şərhlərini gətiririk
            var blog = await _context.Blogs
                .Include(b => b.Comments)
                    .ThenInclude(c => c.AppUser)
                .FirstOrDefaultAsync(b => b.Id == id);




            var relatedAnimes = await _context.Animes
                .OrderByDescending(a => a.Id) // Məsələn, ən son əlavə olunanları gətirsin
                .Select(a => new Anime
                    {
                        Id = a.Id,
                        Title = a.Title,
                        Description = a.Description,
                        ImageUrl = a.ImageUrl // <--- Şəkil məhz bura görə gəlmir
                    })
                    .Take(3)
                    .ToListAsync();


            var viewModel = new BlogDetailsVM
            {
                Blog = blog,
                RelatedAnimes = relatedAnimes
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComment(int blogId, string message)
        {
            if (!User.Identity.IsAuthenticated)
                return Json(new { success = false, message = "Giriş etməlisiniz." });

            if (string.IsNullOrWhiteSpace(message))
                return Json(new { success = false, message = "Mesaj boş ola bilməz!" });

            try
            {
                var comment = new Comment
                {
                    BlogId = blogId,
                    Content = message,
                    AppUserId = User.FindFirstValue(ClaimTypes.NameIdentifier),
                    // Vacib: Modelinizdə UserName var, bunu mütləq doldurmalısınız!
                    UserName = User.Identity.Name ?? "Anonim",
                    CreatedAt = DateTime.Now,
                    IsApproved = true // Bloq şərhlərinin birbaşa görünməsini istəyirsinizsə
                };

                _context.Comments.Add(comment);
                await _context.SaveChangesAsync();

                return Json(new { success = true, user = User.Identity.Name ?? "Anonim", // 'user' olaraq gedir
                    msg = comment.Content
                });
            }
            catch (Exception ex)
            {
                // Xətanı daha rahat görmək üçün error mesajını qaytarırıq
                return Json(new { success = false, message = ex.InnerException?.Message ?? ex.Message });
            }
        }
    }
}