using AnimePortal.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnimePortal.Areas.Admin.Controllers

{
    [Area(nameof(Admin))]
  
    public class DashBoardController : Controller
        
    {
        private readonly AppDbContext _context;

        public DashBoardController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.TotalUsers = _context.Users.Count();
            ViewBag.TotalAnime = _context.Animes.Count();
            ViewBag.TotalEpisodes = _context.Episodes.Count();
            ViewBag.PendingComments = _context.Comments.Count(c => !c.IsApproved);
            ViewBag.MostViewedAnime = _context.Animes.OrderByDescending(a => a.Views).Take(5).ToList();
            ViewBag.RecentUser=_context.Users.OrderByDescending(u => u.Id).Take(5).ToList();
            return View();
        }
    }
}
