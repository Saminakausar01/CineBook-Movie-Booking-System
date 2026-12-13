using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CineBook.Data;
using CineBook.Models;

namespace CineBook.Controllers
{
    public class ShowtimesController : Controller
    {
        private readonly AppDbContext _context;

        public ShowtimesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Showtimes
        public async Task<IActionResult> Index()
        {
            var showtimes = await _context.Showtimes
                .Include(s => s.Movie)
                .ToListAsync();

            return View(showtimes);
        }

        // GET: Showtimes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var showtime = await _context.Showtimes
                .Include(s => s.Movie)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (showtime == null)
                return NotFound();

            return View(showtime);
        }

        // GET: Showtimes/Create
        public async Task<IActionResult> Create()
        {
            await LoadMovies();
            return View();
        }

        // POST: Showtimes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Showtime model)
        {
            ModelState.Remove("Movie");

            bool movieExists = await _context.Movies
                .AnyAsync(m => m.Id == model.MovieId);

            if (!movieExists)
                ModelState.AddModelError("MovieId", "Please select a movie.");

            if (model.ShowDate == default)
                ModelState.AddModelError("ShowDate", "Please select a show date.");

            if (ModelState.IsValid)
            {
                _context.Showtimes.Add(model);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            await LoadMovies(model.MovieId);
            return View(model);
        }

        // GET: Showtimes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var model = await _context.Showtimes.FindAsync(id);

            if (model == null)
                return NotFound();

            await LoadMovies(model.MovieId);
            return View(model);
        }

        // POST: Showtimes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Showtime model)
        {
            if (id != model.Id)
                return NotFound();

            ModelState.Remove("Movie");

            bool movieExists = await _context.Movies
                .AnyAsync(m => m.Id == model.MovieId);

            if (!movieExists)
                ModelState.AddModelError("MovieId", "Please select a movie.");

            if (model.ShowDate == default)
                ModelState.AddModelError("ShowDate", "Please select a show date.");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(model);
                    await _context.SaveChangesAsync();

                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    bool exists = await _context.Showtimes
                        .AnyAsync(s => s.Id == model.Id);

                    if (!exists)
                        return NotFound();

                    throw;
                }
            }

            await LoadMovies(model.MovieId);
            return View(model);
        }

        // GET: Showtimes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var model = await _context.Showtimes
                .Include(s => s.Movie)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (model == null)
                return NotFound();

            return View(model);
        }

        // POST: Showtimes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var model = await _context.Showtimes.FindAsync(id);

            if (model != null)
            {
                _context.Showtimes.Remove(model);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // Load Movies for dropdown
        private async Task LoadMovies(int? selectedMovieId = null)
        {
            var movies = await _context.Movies
                .AsNoTracking()
                .OrderBy(m => m.Title)
                .ToListAsync();

            ViewBag.Movies = new SelectList(
                movies,
                "Id",
                "Title",
                selectedMovieId
            );
        }
    }
}