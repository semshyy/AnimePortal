using AnimePortal.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnimePortal.Controllers
{
    public class QuizController : Controller
    {
        private readonly AppDbContext _context;

        public QuizController(AppDbContext context)
        {
            _context = context;
        }

        // İstifadəçilərin testləri görəcəyi səhifə
        public async Task<IActionResult> Solve()
        {
            // Bütün sualları variantları ilə birgə çəkirik
            var questions = await _context.Questions
                .Include(q => q.Options)
                .ToListAsync();

            return View(questions);
        }

        // Cavabı yoxlamaq üçün Action
        [HttpPost]
        public async Task<IActionResult> CheckAnswer(int questionId, int selectedOptionId)
        {
            var option = await _context.Options
                .FirstOrDefaultAsync(o => o.Id == selectedOptionId && o.QuestionId == questionId);

            if (option == null)
                return Json(new { success = false, message = "Not found" });

            bool isCorrect = option.IsCorrect;
            string msg = isCorrect ? "Correct" : "False";

            return Json(new { success = true, isCorrect = isCorrect, message = msg });
        }
    }
}
