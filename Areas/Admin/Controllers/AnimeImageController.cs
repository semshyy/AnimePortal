using AnimePortal.Data; // Proyekt adın fərqlidirsə bura diqqət et
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Area("Admin")]
[Route("Admin/[controller]/[action]")]
public class AnimeImagesController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _env;

    public AnimeImagesController(AppDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    // Əsas İdarəetmə Səhifəsi
    public async Task<IActionResult> Index(int animeId)
    {
        var anime = await _context.Animes.FirstOrDefaultAsync(a => a.Id == animeId);
        if (anime == null) return NotFound();

        ViewBag.AnimeId = animeId;
        ViewBag.AnimeTitle = anime.Title; // Başlıq üçün

        var images = await _context.AnimeImages
            .Where(x => x.AnimeId == animeId)
            .ToListAsync();

        return View(images); // Siyahını model kimi göndəririk
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(int animeId, IFormFile photo)
    {
        if (photo != null && photo.Length > 0)
        {
            string folder = "img/gallery/";
            string fileName = Guid.NewGuid().ToString() + "_" + photo.FileName;
            string serverPath = Path.Combine(_env.WebRootPath, folder, fileName);

            // Qovluq yoxdursa yarat
            string directory = Path.GetDirectoryName(serverPath);
            if (!Directory.Exists(directory)) Directory.CreateDirectory(directory);

            using (var stream = new FileStream(serverPath, FileMode.Create))
            {
                await photo.CopyToAsync(stream);
            }

            AnimeImage newImage = new AnimeImage
            {
                ImageUrl = "/" + folder + fileName,
                AnimeId = animeId
            };

            _context.AnimeImages.Add(newImage);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index), new { animeId = animeId });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var image = await _context.AnimeImages.FindAsync(id);
        if (image == null) return NotFound();

        int animeId = image.AnimeId;

        // Fiziki faylı silmək
        var filePath = Path.Combine(_env.WebRootPath, image.ImageUrl.TrimStart('/'));
        if (System.IO.File.Exists(filePath)) System.IO.File.Delete(filePath);

        _context.AnimeImages.Remove(image);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index), new { animeId = animeId });
    }
}