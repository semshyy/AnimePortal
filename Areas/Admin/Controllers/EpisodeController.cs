using AnimePortal.Data;
using AnimePortal.Helper;
using AnimePortal.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

[Area("Admin")]

public class EpisodeController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _env;

    public EpisodeController(AppDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    public IActionResult Index()
    {
        var episodes = _context.Episodes
            .Include(e => e.Anime)
            .ToList();
        return View(episodes);
    }

    public IActionResult Create()
    {
        ViewBag.Animes = new SelectList(_context.Animes.Where(a => a.IsActive), "Id", "Title");
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(Episode episode, IFormFile? videoFile)
    {


        if (videoFile != null && videoFile.Length > 0)
        {
            episode.VideoUrl = await videoFile.SaveVideoAsync(_env.WebRootPath);
        }

        _context.Episodes.Add(episode);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var episode = await _context.Episodes.FindAsync(id);
        if (episode == null) return NotFound();

        ViewBag.Animes = new SelectList(_context.Animes.Where(a => a.IsActive), "Id", "Title", episode.AnimeId);
        return View(episode);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, Episode episode, IFormFile? videoFile)
    {
        if (id != episode.Id) return NotFound();
        ModelState.Remove("Anime");
        if (!ModelState.IsValid)
        {
            ViewBag.Animes = new SelectList(_context.Animes.Where(a => a.IsActive), "Id", "Title", episode.AnimeId);
            return View(episode);
        }

        var episodeFromDb = await _context.Episodes.FindAsync(id);
        if (episodeFromDb == null) return NotFound();

        episodeFromDb.Title = episode.Title;
        episodeFromDb.EpisodeNumber = episode.EpisodeNumber;
        episodeFromDb.AnimeId = episode.AnimeId;

        if (videoFile != null && videoFile.Length > 0)
        {
            episodeFromDb.VideoUrl = await videoFile.SaveVideoAsync(_env.WebRootPath);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var episode = await _context.Episodes.FindAsync(id);
        if (episode == null) return NotFound();

        // Soft delete
        episode.AnimeId = 0; // optional: detach from anime
        _context.Episodes.Remove(episode); // or use IsActive=true/false if you add it
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
