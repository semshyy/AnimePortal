using AnimePortal.Data;
using AnimePortal.Helper;
using AnimePortal.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AnimePortal.Areas.Admin.Controllers
{
    [Area(nameof(Admin))]
   
    public class AnimeController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;


        public AnimeController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public IActionResult Index()
        {
            var animes = _context.Animes
                    .Include(a => a.AnimeCategories)
                        .ThenInclude(ac => ac.Category).ToList();
            return View(animes);
        }
        public IActionResult Create()
        {
            var categories = _context.Categories.ToList();
            ViewBag.categories = new SelectList(categories, "Id", "CategoryName");
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(
            Anime anime,
            IFormFile photo,
            List<int> SelectedCategoryIds)
        {
            ViewBag.categories = new SelectList(
                _context.Categories.ToList(),
                "Id",
                "CategoryName"
            );

            // Category yoxlanışı
            if (SelectedCategoryIds == null || !SelectedCategoryIds.Any())
            {
                ViewBag.error = "Category seçilməyib";
                return View(anime);
            }

            // Şəkil yoxlanışı
            if (photo == null || photo.Length == 0)
            {
                ModelState.AddModelError("photo", "Şəkil seçilməyib");
                return View(anime);
            }

            // Şəkil save
            string path = "/img/" + Guid.NewGuid() + Path.GetExtension(photo.FileName);
            using FileStream fs = new(_env.WebRootPath + path, FileMode.Create);
            await photo.CopyToAsync(fs);

            anime.ImageUrl = path;
            anime.ReleaseDate = anime.ReleaseDate;
            anime.IsActive = true;

            anime.Score = 0;
            anime.ScoreCount = 0;
            anime.Rating = anime.Rating;
            anime.RatingCount = 0;
            anime.Votes = 0;
            anime.Views = 0;

            // ⭐ CATEGORY RELATION
            anime.AnimeCategories = SelectedCategoryIds
                .Select(id => new AnimeCategory
                {
                    CategoryId = id
                }).ToList();

            await _context.Animes.AddAsync(anime);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }




        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var anime = await _context.Animes
                                      .Include(a => a.AnimeCategories) // ← BURADA VACİB
                                      .FirstOrDefaultAsync(a => a.Id == id);

            if (anime == null)
                return NotFound();

            ViewBag.categories = new SelectList(
                _context.Categories.ToList(),
                "Id",
                "CategoryName"
            );

            return View(anime);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(
            int id,
            Anime anime,
            IFormFile? photo,
            List<int> SelectedCategoryIds)
        {
            // 1️⃣ DB-dən mövcud anime-i fetch et
            var animeFromDb = await _context.Animes
                .Include(a => a.AnimeCategories)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (animeFromDb == null)
                return NotFound("Anime DB-də tapılmadı!");

            // 2️⃣ ModelState yoxlaması
            

            // 3️⃣ Text sahələri update et
            animeFromDb.Title = anime.Title;
            animeFromDb.Description = anime.Description;
            animeFromDb.Type = anime.Type;
            animeFromDb.Studio = anime.Studio;
            animeFromDb.Duration = anime.Duration;
            animeFromDb.Status = anime.Status;
            animeFromDb.Quality = anime.Quality;
            animeFromDb.IsActive = anime.IsActive;
            animeFromDb.ReleaseDate = anime.ReleaseDate;
            animeFromDb.Rating= anime.Rating;

            // 4️⃣ Photo update
            if (photo != null && photo.Length > 0)
            {
                string path = "/img/" + Guid.NewGuid() + Path.GetExtension(photo.FileName);
                using FileStream fs = new(_env.WebRootPath + path, FileMode.Create);
                await photo.CopyToAsync(fs);
                animeFromDb.ImageUrl = path;
            }

            // 5️⃣ Category update
            animeFromDb.AnimeCategories.Clear();
            if (SelectedCategoryIds != null && SelectedCategoryIds.Any())
            {
                animeFromDb.AnimeCategories = SelectedCategoryIds
                    .Select(id => new AnimeCategory
                    {
                        AnimeId = animeFromDb.Id,
                        CategoryId = id
                    }).ToList();
            }

            // 6️⃣ EF Core save
            _context.Animes.Update(animeFromDb);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var anime = await _context.Animes
                .FirstOrDefaultAsync(a => a.Id == id);

            if (anime == null)
                return NotFound();

            return View(anime); // Confirm page
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var anime = await _context.Animes
                .FirstOrDefaultAsync(a => a.Id == id);

            if (anime == null)
                return NotFound();

            // Soft delete
            anime.IsActive = false;

            _context.Animes.Update(anime);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Restore(int id)
        {
            var anime = await _context.Animes
                .FirstOrDefaultAsync(a => a.Id == id);

            if (anime == null)
                return NotFound();

            // Restore: soft deleted anime-i aktiv et
            anime.IsActive = true;

            _context.Animes.Update(anime);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }




    }
}
