using AnimePortal.Areas.Admin.ViewModels;
using AnimePortal.Data;
using AnimePortal.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnimePortal.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class QuizController : Controller
    {
        private readonly AppDbContext _context;

        public QuizController(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var questions = await _context.Questions.Include(q => q.Options).ToListAsync();
            return View(questions);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View(new QuestionCreateVM());
        }
        [HttpPost]
        public async Task<IActionResult> Create(QuestionCreateVM model)
        {
            if (string.IsNullOrEmpty(model.QuestionText)) return View(model);

            var newQuestion = new Question
            {
                Text = model.QuestionText,
                Options = new List<Option>()
            };

            for (int i = 0; i < model.Options.Count; i++)
            {
                newQuestion.Options.Add(new Option
                {
                    Text = model.Options[i],
                    IsCorrect = (i == model.CorrectOptionIndex) // Seçilən index-i true edir
                });
            }

            _context.Questions.Add(newQuestion);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var question = await _context.Questions
                .Include(q => q.Options)
                .FirstOrDefaultAsync(q => q.Id == id);

            if (question == null) return NotFound();

            var model = new QuestionCreateVM
            {
                QuestionText = question.Text,
                Options = question.Options.Select(o => o.Text).ToList(),
                CorrectOptionIndex = question.Options.FindIndex(o => o.IsCorrect)
            };

            ViewBag.QuestionId = id; 
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, QuestionCreateVM model)
        {
            var question = await _context.Questions
                .Include(q => q.Options)
                .FirstOrDefaultAsync(q => q.Id == id);

            if (question == null) return NotFound();

            // Sualın mətnini yeniləyirik
            question.Text = model.QuestionText;

            // Variantları yeniləyirik
            for (int i = 0; i < question.Options.Count; i++)
            {
                question.Options[i].Text = model.Options[i];
                question.Options[i].IsCorrect = (i == model.CorrectOptionIndex);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        [ValidateAntiForgeryToken] 
        public async Task<IActionResult> Delete(int id)
        {
            var question = await _context.Questions.FindAsync(id);

            if (question == null)
            {
                return NotFound();
            }

            _context.Questions.Remove(question);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
