
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CineBook.Data;
using CineBook.Models;

public class BookingsController : Controller
{
    private readonly AppDbContext _context;

    public BookingsController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var bookings = await _context.Bookings
            .Include(b => b.Showtime)
            .ThenInclude(s => s.Movie)
            .ToListAsync();

        return View(bookings);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var booking = await _context.Bookings
            .Include(b => b.Showtime)
            .ThenInclude(s => s!.Movie)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (booking == null) return NotFound();

        return View(booking);
    }

    // GET: Bookings/Create
    public async Task<IActionResult> Create()
    {
        var customerId = HttpContext.Session.GetInt32("CustomerId");

        if (customerId == null)
        {
            return RedirectToAction("Login", "Customer");
        }

        await LoadShowtimes();
        return View("~/Views/Bookings/Create.cshtml");
    }

    private async Task LoadShowtimes()
    {
        var showtimes = await _context.Showtimes
            .Include(s => s.Movie)
            .ToListAsync();

        ViewBag.ShowtimeId = new SelectList(
            showtimes.Select(s => new
            {
                Id = s.Id,
                Display = (s.Movie != null ? s.Movie.Title : "Unknown Movie")
                    + " - " + s.ShowDate.ToString("dd/MM/yyyy")
                    + " - " + s.ShowTime.ToString(@"hh\:mm")
            }),
            "Id",
            "Display"
        );
    }

    // POST: Bookings/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("UserId,ShowtimeId,TicketCategory,NumberOfTickets,ChildConcessionCount")]
        Booking booking)
    {
        ModelState.Remove(nameof(Booking.TotalPrice));
        ModelState.Remove(nameof(Booking.BookingNumber));
        ModelState.Remove(nameof(Booking.BookingDate));
        ModelState.Remove(nameof(Booking.Showtime));

        if (booking.NumberOfTickets < 1)
            ModelState.AddModelError(
                "NumberOfTickets",
                "Please select at least 1 ticket.");

        if (booking.ChildConcessionCount < 0 ||
            booking.ChildConcessionCount > booking.NumberOfTickets)
        {
            ModelState.AddModelError(
                "ChildConcessionCount",
                "Child tickets cannot exceed the total number of tickets.");
        }
        var customerId = HttpContext.Session.GetInt32("CustomerId");

        if (customerId == null)
        {
            return RedirectToAction("Login", "Customer");
        }

        booking.UserId = customerId.Value.ToString();

        var showtime = await _context.Showtimes
            .FirstOrDefaultAsync(s => s.Id == booking.ShowtimeId);

        if (showtime == null)
            ModelState.AddModelError("ShowtimeId", "Please select a valid showtime.");

        if (!ModelState.IsValid)
        {
            await LoadShowtimes();
            return View("~/Views/Bookings/Create.cshtml", booking);
        }

        int bookedSeats = await _context.Bookings
            .Where(b => b.ShowtimeId == booking.ShowtimeId)
            .SumAsync(b => (int?)b.NumberOfTickets) ?? 0;

        int availableSeats = showtime!.TotalSeats - bookedSeats;

        if (booking.NumberOfTickets > availableSeats)
        {
            ModelState.AddModelError(
                "NumberOfTickets",
                $"Only {availableSeats} seats are available.");

            await LoadShowtimes();
            return View("~/Views/Bookings/Create.cshtml", booking);
        }

        decimal categoryMultiplier = booking.TicketCategory switch
        {
            "Premium" => 1.5m,
            "VIP" => 2m,
            _ => 1m
        };

        int adultTickets = booking.NumberOfTickets -
                           booking.ChildConcessionCount;

        decimal ticketPrice = showtime.TicketPrice * categoryMultiplier;

        booking.TotalPrice =
            (adultTickets * ticketPrice) +
            (booking.ChildConcessionCount * ticketPrice * 0.5m);

        booking.BookingNumber =
            "CB" + Guid.NewGuid().ToString("N")[..8].ToUpper();

        booking.BookingDate = DateTime.Now;

        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var booking = await _context.Bookings.FindAsync(id);
        if (booking == null) return NotFound();

        await LoadShowtimes();
        return View(booking);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int? id,
        [Bind("Id,UserId,ShowtimeId,TicketCategory,NumberOfTickets,ChildConcessionCount,TotalPrice,BookingNumber,BookingDate")]
        Booking booking)
    {
        if (id != booking.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(booking);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BookingExists(booking.Id)) return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        await LoadShowtimes();
        return View(booking);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var booking = await _context.Bookings
            .Include(b => b.Showtime)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (booking == null) return NotFound();

        return View(booking);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var booking = await _context.Bookings.FindAsync(id);

        if (booking != null)
        {
            _context.Bookings.Remove(booking);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private bool BookingExists(int? id)
    {
        return _context.Bookings.Any(e => e.Id == id);
    }
}
