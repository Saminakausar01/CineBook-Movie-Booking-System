
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CineBook.Data;
using CineBook.Models;

namespace CineBook.Controllers
{
    public class ReviewsController : Controller
    {
        private readonly AppDbContext _context;

        public ReviewsController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var reviews = await _context.Reviews
                .Include(r => r.Movie)
                .ToListAsync();

            return View(reviews);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Movies = await _context.Movies.ToListAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Review review)
        {
            if (ModelState.IsValid)
            {
                review.CreatedAt = DateTime.Now;
                _context.Reviews.Add(review);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Movies = await _context.Movies.ToListAsync();
            return View(review);
        }
    }
}
