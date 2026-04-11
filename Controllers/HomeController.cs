using AnimePortal.Data;
using AnimePortal.Models;
using AnimePortal.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Security.Claims;

namespace AnimePortal.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _context;

        public HomeController(ILogger<HomeController> logger, AppDbContext context = null)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.TopAnimes = await _context.Animes
                .Include(a => a.Episodes)
                .Include(a => a.Comments)
                .OrderByDescending(a => a.Views)
                .Take(5)
                .AsNoTracking()
                .ToListAsync();


            var sliderAnimes = _context.Animes
                .Where(x => x.IsActive == true)       // filter öncə gəlir
                .Include(a => a.AnimeCategories)      // pivot table
                    .ThenInclude(ac => ac.Category).OrderByDescending(x=> x.ReleaseDate).Take(5)   // kateqoriyalar
                .ToList();


            var popularAnimes = _context.Animes
                .Include(a => a.Comments)
                .Include(x => x.Episodes)
                .OrderByDescending(x => x.Views).Take(6).ToList();
            var TopViewedAnimes = _context.Animes
                .Include(a => a.Comments)
                .OrderByDescending(x => x.Views)
                .Take(5)
                .ToList();
            var trendingnow = _context.Animes
                .Include(a => a.Comments)
                .Include(x => x.Episodes)
                .OrderByDescending(x => x.Views).Take(6).ToList();

            var recentlyaddedshows = _context.Animes.Include(a => a.Comments).Include(x => x.Episodes).OrderByDescending(x => x.Id).Take(6).ToList();

            var liveaction = _context.Animes.Include(a => a.Comments).Include(x => x.Episodes).OrderByDescending(x => x.ReleaseDate).Take(6).ToList();
            var newcomment=_context.Animes.Include(a => a.Comments).Include(x => x.Episodes).OrderByDescending(x=> x.Views).Take(4).ToList();


            HomeVM homeVM = new()
            {
                SliderAnimes = sliderAnimes,
                PopularAnimes = popularAnimes,
                TopViewedAnimes = TopViewedAnimes,
                TrendingNow = trendingnow,
                RecentlyAddedShows = recentlyaddedshows,
                LiveAction = liveaction,
                NewComment=newcomment
            };
            return View(homeVM);
        }
        public async Task<IActionResult> MyFavorites()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return RedirectToAction("Login", "Login");

            // İstifadəçinin favoritlərini tapırıq və Anime məlumatlarını bura daxil edirik (Include)
            var favorites = await _context.Favorites
                .Where(f => f.AppUserId == userId)
                .Include(f => f.Anime)
                .Select(f => f.Anime) // Bizə yalnız Anime obyektləri lazımdır
                .ToListAsync();

            return View(favorites);
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
