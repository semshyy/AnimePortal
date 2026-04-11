using AnimePortal.Data;
using AnimePortal.Helper;
using AnimePortal.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

[Area("Admin")]


public class BlogController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _env;

    public BlogController(AppDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env; // wwwroot yolunu götürmək üçün
    }
    // 📌 /admin/blog
    [HttpGet]
    [Route("/admin/blog")]
    public async Task<IActionResult> Index()
    {
        var blogs = await _context.Blogs.ToListAsync();
        return View(blogs);
    }

    // ➕ /admin/blog/Create GET
    [HttpGet("Create")]
    public IActionResult Create()
    {
        return View();
    }

    // ➕ /admin/blog/Create POST
    [HttpPost("Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Blog blog, IFormFile photo)
    {
        ModelState.Remove("ImageUrl");
        ModelState.Remove("Comments");
        ModelState.Remove("Link");

        if (photo == null || photo.Length == 0)
        {
            ModelState.AddModelError("photo", "Şəkil seçilməyib");
            return View(blog);
        }
        if (string.IsNullOrEmpty(blog.Link))
        {
            blog.Link = blog.Title.Replace(" ", "-").ToLower(); // Sadə slug nümunəsi
        }
        // Şəkil save
        string path = "/img/" + Guid.NewGuid() + Path.GetExtension(photo.FileName);
        using FileStream fs = new(_env.WebRootPath + path, FileMode.Create);
        await photo.CopyToAsync(fs);

        blog.ImageUrl = path;
        blog.Date = DateTime.Now; 

        await _context.Blogs.AddAsync(blog);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));

    }

    // ✏️ /admin/blog/Edit/1 GET
    [HttpGet("Edit/{id}")]
    public async Task<IActionResult> Edit(int id)
    {
        
        var blog = await _context.Blogs.FindAsync(id);
        if (blog == null) return NotFound();

        return View(blog);
    }

    // ✏️ /admin/blog/Edit/1 POST
    [HttpPost("Edit/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Blog blog, IFormFile photo)
    {
        ModelState.Remove("Anime");
        ModelState.Remove("AnimeId");
        ModelState.Remove("ImageUrl");
        ModelState.Remove("Comments");
        ModelState.Remove("Link");
        if (!ModelState.IsValid)
            return View(blog);
        if (string.IsNullOrEmpty(blog.Link))
        {
            blog.Link = blog.Title.Replace(" ", "-").ToLower(); // Sadə slug nümunəsi
        }
        if (blog.ImageUrl != null)
        {
            string path = "/img/" + Guid.NewGuid() + Path.GetExtension(photo.FileName);
            using FileStream fs = new(_env.WebRootPath + path, FileMode.Create);
            await photo.CopyToAsync(fs);

            blog.ImageUrl = path;
        }
        blog.Date = DateTime.Now; 
        _context.Blogs.Update(blog);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // ❌ /admin/blog/Delete/1 POST
    [HttpPost("Delete/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var blog = await _context.Blogs.FindAsync(id);
        if (blog == null) return NotFound();

        _context.Blogs.Remove(blog);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}
