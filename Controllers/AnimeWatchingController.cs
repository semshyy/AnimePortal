using AnimePortal.Data;
using AnimePortal.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace AnimePortal.Controllers
{
    public class AnimeWatchingController : Controller
    {
        private readonly AppDbContext _context;

        public AnimeWatchingController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> Watch(int animeId, int? episodeId)
        {
            // Həmin animeyə aid olan BÜTÜN bölümləri bazadan çəkirik
            var allEpisodes = await _context.Episodes
                .Include(e => e.Anime) // Anime adını və s. görmək üçün
                .Include(e => e.Comments).ThenInclude(c => c.AppUser) // Şərhlər üçün
                .Where(e => e.AnimeId == animeId)
                .OrderBy(e => e.EpisodeNumber)
                .ToListAsync();

            if (!allEpisodes.Any()) return NotFound("Bu animeyə aid heç bir bölüm tapılmadı.");

            Episode currentEpisode;

            if (episodeId.HasValue)
            {
                // Əgər keçid edilibsə, ID-yə uyğun olanı tap
                currentEpisode = allEpisodes.FirstOrDefault(e => e.Id == episodeId);
            }
            else
            {
                // İlk açılışdırsa, EpisodeNumber-i 1 olanı tap, yoxdursa siyahıdakı ilkini götür
                currentEpisode = allEpisodes.FirstOrDefault(e => e.EpisodeNumber == 1)
                                 ?? allEpisodes.First();
            }

            if (currentEpisode == null) return NotFound();

            // Siyahını view-da istifadə etmək üçün ViewBag-ə və ya Model-ə ötürə bilərsən.
            // Ən yaxşısı Episode modelinin içindəki Anime.Episodes-u doldurmaqdır:
            currentEpisode.Anime.Episodes = allEpisodes;

            return View(currentEpisode);
        }
        // Gemini API-dan gələn cavabı oxumaq üçün köməkçi siniflər
        private class GeminiResponse { public List<Candidate> candidates { get; set; } }
        private class Candidate { public Content content { get; set; } }
        private class Content { public List<Part> parts { get; set; } }
        private class Part { public string text { get; set; } }

        // Gemini ilə Spoiler yoxlayan metod
        private async Task<bool> IsSpoilerWithGemini(string text)
        {
            // Sənin curl kodundakı məlumatlar
            string apiKey = "";
            string url = $"";

            using var client = new HttpClient();

            var requestBody = new
            {
                contents = new[]
                {
                new {
                    parts = new[] {
                        new { text = $"Is this anime comment a spoiler? Reply ONLY 'YES' or 'NO'. Comment: {text}" }
                    }
                    }
                }
            };

            try
            {
                var json = System.Text.Json.JsonSerializer.Serialize(requestBody);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                var response = await client.PostAsync(url, content);

                // 429 xətası gəlsə, proqram donmasın deyə:
                if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests) return false;

                if (response.IsSuccessStatusCode)
                {
                    var responseJson = await response.Content.ReadAsStringAsync();
                    return responseJson.ToUpper().Contains("YES");
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddComment(int AnimeId, string Message, int EpisodeId )
        {
            // AI rəyi yoxlayır
            bool isSpoiler = await IsSpoilerWithGemini(Message);

            string finalMessage = isSpoiler ? "[SPOILER] " + Message : Message;

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userName = User.Identity.Name;

            var newComment = new Comment
            {
                AnimeId = AnimeId,
                EpisodeId = EpisodeId,
                Content = finalMessage,
                AppUserId = userId,
                UserName = userName ?? "Anonim",
                CreatedAt = DateTime.Now
            };

            _context.Comments.Add(newComment);

            // Program.cs-dəki RetryOnFailure bazanı qoruyur
            await _context.SaveChangesAsync();

            return Json(new { success = true, user = newComment.UserName, msg = newComment.Content });
        }

    }
}
