using AnimePortal.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // Include üçün lazımdır
using System.Threading.Tasks;

namespace AnimePortal.Controllers
{
    // Controller adından "1" rəqəmini sildik
    public class CategoriesController : Controller
    {
        private readonly AppDbContext _context;

        // Constructor mütləq olmalıdır ki, bazaya qoşula bilsin
        public CategoriesController(AppDbContext context)
        {
            _context = context;
        }


        // Metodun adını Index qoysan URL daha sadə olar: /Categories/Index/1

        public async Task<IActionResult> Category(int? id, int page = 1, string order = "")
        {
            int pageSize = 12;

            // 1. Kateqoriya siyahısını həmişə çəkirik (View-dakı dropdown üçün)
            ViewBag.Categories = await _context.Categories.ToListAsync();

            // 2. Anime sorğusunu başladırıq
            var query = _context.Animes
                .Include(a => a.Episodes)
                .Include(a => a.AnimeCategories)
                .Include(a => a.Comments)
                .AsQueryable();

            // 3. Əgər ID varsa, həmin kateqoriyaya aid olanları filtrle
            if (id.HasValue && id > 0)
            {
                query = query.Where(a => a.AnimeCategories.Any(ac => ac.CategoryId == id));
                ViewBag.CurrentCategoryId = id;
            }

            // 4. Sıralama (Performans üçün mütləq ToList-dən əvvəl)
            query = order switch
            {
                "A-Z" => query.OrderBy(a => a.Title),
                "1-10" => query.OrderBy(a => a.Views),
                "10-50" => query.OrderByDescending(a => a.Views),
                _ => query.OrderByDescending(a => a.Id) // Default: Ən son əlavə olunanlar
            };

            // 5. Pagination (Səhifələmə)
            int totalItems = await query.CountAsync();
            var pagedAnimes = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // View-a lazımlı dataları ötürürük
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalItems / pageSize);
            ViewBag.CurrentOrder = order;

            ViewBag.TopViews = await _context.Animes
                .Include(a => a.Episodes) // Bölüm sayını göstərmək üçün
                    .OrderByDescending(a => a.Views)
                .Take(5)
                .ToListAsync();

            var now = DateTime.Now;

            // Day: Son 24 saatda çıxan ən çox baxılan 3 anime
            ViewBag.TopAnimes = await _context.Animes
                .Include(a => a.Episodes)
                .OrderByDescending(a => a.Views)
                .Take(5)
                .AsNoTracking()
                .ToListAsync();

            ViewBag.RecentComments = await _context.Comments
              .Include(c => c.Anime)
              .OrderByDescending(c => c.CreatedAt) // Ən son yazılanlar başda
                  .Take(4) // Cəmi 4 dənə bəsdir
                  .ToListAsync();


            return View(pagedAnimes); // Artıq Model olaraq List<Anime> göndəririk
        }
    }
}