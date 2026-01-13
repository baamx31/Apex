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

            if (booking.Event.IsCancelled)
                ErrorMessage = "Cannot mark attendance for a cancelled event.";

            Booking = booking;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var booking = await _db.GuestBookings
                .Include(b => b.Event)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null) return NotFound();

            if (booking.Event.IsCancelled)
            {
                TempData["Error"] = "Cannot mark attendance for a cancelled event.";
                return RedirectToPage("/Bookings/Index");
            }

            booking.HasAttended = true;
            await _db.SaveChangesAsync();

            TempData["Success"] = "Attendance marked.";

            return RedirectToPage("/Bookings/Index");
        }
    }
}
