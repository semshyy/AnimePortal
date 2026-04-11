using AnimePortal.Data;
using AnimePortal.Models;
using Humanizer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using NuGet.Common;
using System.Security.Claims;
using System.Threading.Tasks;

namespace AnimePortal.Controllers
{
    public class AnimeDetailsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IHttpContextAccessor _contextAccessor;
        public AnimeDetailsController(AppDbContext context, IHttpContextAccessor contextAccessor = null)
        {
            _context = context;
            _contextAccessor = contextAccessor;
        }

        public async Task<IActionResult> Detail(int id)
        {
            // 1️⃣ Anime-i gətiririk
            var animedetail = await _context.Animes
                .Include(a => a.Episodes)
                .Include(a => a.AnimeCategories).ThenInclude(ac => ac.Category)
                .Include(a => a.Comments).ThenInclude(c => c.AppUser)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (animedetail == null)
                return NotFound();

            // 2️⃣ İstifadəçinin favoriy olub-olmadığını yoxlayırıq
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId != null)
            {
                ViewBag.IsFollowed = await _context.Favorites
                    .AnyAsync(f => f.AnimeId == id && f.AppUserId == userId);
            }
            else
            {
                ViewBag.IsFollowed = false;
            }

            // 3️⃣ Cookie-dən baxışları oxuyuruq
            var cookieValue = Request.Cookies["Views"];
            List<string> viewedIds = string.IsNullOrEmpty(cookieValue)
                ? new List<string>()
                : cookieValue.Split('-').ToList();

            // 4️⃣ Əgər cookie-də yoxdursa və ya 24 saatdan çox keçibsə, views artır
            bool shouldIncrease = !viewedIds.Contains(id.ToString());

            if (shouldIncrease)
            {
                animedetail.Views = (animedetail.Views ?? 0) + 1;

                // Cookie-də bu id-ni əlavə edirik
                viewedIds.Add(id.ToString());
                string newCookieValue = string.Join("-", viewedIds);

                CookieOptions options = new CookieOptions
                {
                    Secure = false, // test üçün; production-da true et
                    Expires = DateTime.Now.AddHours(24), // 24 saat sonra yenidən saya bilər
                    HttpOnly = true,
                    Path = "/"
                };
                Response.Cookies.Append("Views", newCookieValue, options);

                // Database-də save edirik
                await _context.SaveChangesAsync();
            }

            // 5️⃣ Təklif olunan animeləri göstəririk
            ViewBag.SuggestedAnimes = await _context.Animes
                .Where(a => a.Id != id)
                .OrderByDescending(a => a.Views)
                .Take(5)
                .ToListAsync();

            return View(animedetail);
        }

        public async Task<IActionResult> More(int id)
        {
            var anime = await _context.Animes
                .Where(x => x.Id == id)
                .Include(a => a.Episodes)
                .Include(a => a.AnimeImages)
                .Include(a => a.AnimeCategories)
                .ThenInclude(ac => ac.Category)
                .FirstOrDefaultAsync();

            if (anime == null) return NotFound();

            return View(anime);
        }
        public async Task<IActionResult> Search(string keyword)
        {
            if (string.IsNullOrEmpty(keyword))
            {
                return RedirectToAction("Index", "Home");
            }

            // Başlığında keyword keçən animeləri tapırıq
            var results = await _context.Animes
        .Where(a => a.Title.Contains(keyword))
        .ToListAsync();

            return View(results); // Axtarış nəticələri üçün Search.cshtml lazımdır
        }
        [HttpPost]
        public async Task<IActionResult> GiveVote(int animeId, int starCount)
        {
            // 1️⃣ Cookie-ni oxuyuruq və siyahıya çeviririk
            var votedCookie = Request.Cookies["VotedAnimes"];
            List<string> votedList = string.IsNullOrEmpty(votedCookie)
                ? new List<string>()
                : votedCookie.Split('-', StringSplitOptions.RemoveEmptyEntries).ToList();

            // 2️⃣ Əgər user artıq səs veribsə, geri dönürük
            if (votedList.Contains(animeId.ToString()))
            {
                return Json(new { success = false, message = "You have already voted for this anime!" });
            }

            // 3️⃣ Anime-i tapırıq
            var anime = await _context.Animes.FindAsync(animeId);
            if (anime == null)
                return Json(new { success = false, message = "Anime not found!" });

            // 4️⃣ Yeni score hesablamaq
            double currentScore = anime.Score ?? 0;
            int currentCount = anime.ScoreCount ?? 0;

            double totalPoints = (currentScore * currentCount) + starCount;
            anime.ScoreCount = currentCount + 1;
            anime.Score = totalPoints / anime.ScoreCount;

            // 5️⃣ Database-də save edirik
            await _context.SaveChangesAsync();

            // 6️⃣ Cookie-də bu ID-ni saxlayırıq ki, user təkrar səs verə bilməsin
            votedList.Add(animeId.ToString());
            string newVotedValue = string.Join("-", votedList);

            CookieOptions options = new CookieOptions
            {
                Expires = DateTime.Now.AddYears(1),
                HttpOnly = true,
                Secure = false, // test üçün; production-da true et
                Path = "/" // VACİB: bütün sayt üçün keçərli olsun
            };
            Response.Cookies.Append("VotedAnimes", newVotedValue, options);

            // 7️⃣ JSON ilə geri dönürük
            return Json(new
            {
                success = true,
                message = "Your vote has been recorded!",
                newScore = anime.Score.Value.ToString("0.0"),
                newCount = anime.ScoreCount
            });
        }

        [HttpPost]
        public async Task<IActionResult> ToggleFollow(int animeId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Json(new { success = false, message = "Please login to follow!" });

            var existing = await _context.Favorites
              .FirstOrDefaultAsync(f => f.AnimeId == animeId && f.AppUserId == userId);

            if (existing != null)
            {
                _context.Favorites.Remove(existing);
                await _context.SaveChangesAsync();
                return Json(new { success = true, status = "unfollowed", message = "Removed from favorites" });
            }

            var favorite = new Favorite { AnimeId = animeId, AppUserId = userId };
            _context.Favorites.Add(favorite);
            await _context.SaveChangesAsync();

            return Json(new { success = true, status = "followed", message = "Added to favorites" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComment(int animeId, string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return Json(new { success = false, message = "The message cannot be left blank" });

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userName = User.Identity.Name;

            if (userId == null)
                return Json(new { success = false, message = "You must be logged in to post a comment" });

            var newComment = new Comment
            {
                AnimeId = animeId,               // 🔥 AnimeId → BlogId
                Content = message,               // 🔥 Message → message
                AppUserId = userId,
                UserName = userName ?? "Anonim",
                CreatedAt = DateTime.UtcNow
            };

            _context.Comments.Add(newComment);
            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                user = newComment.UserName,
                msg = newComment.Content
            });
        }
    }
}

