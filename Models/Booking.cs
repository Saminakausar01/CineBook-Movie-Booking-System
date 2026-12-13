
using System;

namespace CineBook.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public int ShowtimeId { get; set; }
        public Showtime? Showtime { get; set; }
        public string TicketCategory { get; set; } = "Standard";
        public int NumberOfTickets { get; set; }
        public int ChildConcessionCount { get; set; }
        public decimal TotalPrice { get; set; }
        public string BookingNumber { get; set; } = string.Empty;
        public DateTime BookingDate { get; set; } = DateTime.Now;
    }
}
