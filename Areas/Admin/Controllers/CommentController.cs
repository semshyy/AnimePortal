
using AnimePortal.Data;
using AnimePortal.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnimePortal.Areas.Admin.Controllers
{
    [Area("Admin")]
    
    public class CommentController : Controller
    {
        private readonly AppDbContext _context;
        public CommentController(AppDbContext context) => _context = context;

        // GET: Admin/Comment (List All)
        public async Task<IActionResult> Index()
        {
            var comments = await _context.Comments
                .Include(c => c.AppUser)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
            return View(comments);
        }

        // GET: Admin/Comment/Approve/5 (Show confirmation page)
        [HttpGet]
        public async Task<IActionResult> Approve(int id)
        {
            var comment = await _context.Comments.FindAsync(id);
            if (comment == null) return NotFound();
            return View(comment);
        }

        // POST: Admin/Comment/Approve/5 (Update database)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveConfirmed(int id)
        {
            var comment = await _context.Comments.FindAsync(id);
            if (comment != null)
            {
                comment.IsApproved = true;
                await _context.SaveChangesAsync();
                TempData["Success"] = "Comment approved successfully!";
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: Admin/Comment/Delete/5 (Show confirmation page)
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var comment = await _context.Comments.FindAsync(id);
            if (comment == null) return NotFound();
            return View(comment);
        }

        // POST: Admin/Comment/Delete/5 (Remove from database)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var comment = await _context.Comments.FindAsync(id);
            if (comment != null)
            {
                _context.Comments.Remove(comment);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Comment deleted successfully!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}