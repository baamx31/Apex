using Apex.Events.Data;
using Apex.Events.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Apex.Events.Pages.Bookings
{
    public class AttendModel : PageModel
    {
        private readonly EventsDbContext _db;

        public GuestBooking Booking { get; set; } = null!;
        public string? ErrorMessage { get; set; }

        public AttendModel(EventsDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var booking = await _db.GuestBookings
                .Include(b => b.Guest)
                .Include(b => b.Event)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null) return NotFound();

            // rules
            if (booking.Event.IsCancelled)
                ErrorMessage = "Cannot mark attendance for a cancelled event.";

            // only allow attendance on the event date or after (not before)
            if (booking.Event.Date.Date > DateTime.Today)
                ErrorMessage = "You can only mark attendance on the event date (or after).";

            Booking = booking;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var booking = await _db.GuestBookings
                .Include(b => b.Event)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null) return NotFound();

            if (booking.Event.IsCancelled) return RedirectToPage("/Bookings/Index");
            if (booking.Event.Date.Date > DateTime.Today) return RedirectToPage("/Bookings/Index");

            booking.HasAttended = true;
            await _db.SaveChangesAsync();

            return RedirectToPage("/Bookings/Index");
        }
    }
}
