using AnimePortal.Data;
using AnimePortal.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnimePortal.Controllers
{
    public class BlogController : Controller
    {
        private readonly AppDbContext _context; // Yalnız bir dənə!

        public BlogController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Bütün blogları siyahı kimi çəkirik
            var blogs = await _context.Blogs.OrderByDescending(x => x.Date).ToListAsync();
            return View(blogs);
        }
    }
    }
