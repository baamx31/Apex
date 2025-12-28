using Apex.Events.Data;
using Apex.Events.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Apex.Events.Pages.Bookings
{
    public class DeleteModel : PageModel
    {
        private readonly EventsDbContext _db;

        public DeleteModel(EventsDbContext db)
        {
            _db = db;
        }

        public GuestBooking Booking { get; set; } = null!;
        public string? ErrorMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var booking = await _db.GuestBookings
                .Include(b => b.Guest)
                .Include(b => b.Event)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null) return NotFound();

            // block cancelling if past or cancelled event
            if (booking.Event.IsCancelled || booking.Event.Date.Date < DateTime.Today)
            {
                ErrorMessage = "You can only cancel bookings for upcoming (not cancelled) events.";
            }

            Booking = booking;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var booking = await _db.GuestBookings
                .Include(b => b.Event)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null) return NotFound();

            if (booking.Event.IsCancelled || booking.Event.Date.Date < DateTime.Today)
            {
                // safety: block on server too
                return RedirectToPage("/Bookings/Index");
            }

            _db.GuestBookings.Remove(booking);
            await _db.SaveChangesAsync();

            return RedirectToPage("/Bookings/Index");
        }
    }
}
