using Apex.Events.Data;
using Apex.Events.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Apex.Events.Pages.Bookings
{
    public class CreateModel : PageModel
    {
        private readonly EventsDbContext _db;

        public List<EventPost> Events { get; set; } = new();
        public List<Guest> Guests { get; set; } = new();

        [BindProperty]
        public int GuestId { get; set; }

        [BindProperty]
        public int EventId { get; set; }

        public string? ErrorMessage { get; set; }

        public CreateModel(EventsDbContext db)
        {
            _db = db;
        }
        public async Task<IActionResult> OnGetAsync(int? eventId)
        {
            Guests = await _db.Guests.AsNoTracking().ToListAsync();

            Events = await _db.Events
                .Include(e => e.EventType)
                .Where(e => !e.IsCancelled && e.Date.Date >= DateTime.Today)
                .OrderBy(e => e.Date)
                .AsNoTracking()
                .ToListAsync();

            if (eventId.HasValue)
            {
                var selected = await _db.Events.AsNoTracking().FirstOrDefaultAsync(e => e.Id == eventId.Value);
                if (selected == null) return NotFound();

                if (selected.IsCancelled || selected.Date.Date < DateTime.Today)
                {
                    ErrorMessage = "You can only add guests to upcoming (not cancelled) events.";
                    return Page();
                }

                EventId = eventId.Value;
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            Guests = await _db.Guests.AsNoTracking().ToListAsync();
            Events = await _db.Events
                .Include(e => e.EventType)
                .Where(e => !e.IsCancelled && e.Date.Date >= DateTime.Today)
                .OrderBy(e => e.Date)
                .AsNoTracking()
                .ToListAsync();

            if (!ModelState.IsValid)
                return Page();

            var ev = await _db.Events.FirstOrDefaultAsync(e => e.Id == EventId);
            if (ev == null) return NotFound();

            if (ev.IsCancelled || ev.Date.Date < DateTime.Today)
            {
                ErrorMessage = "You can only add guests to upcoming (not cancelled) events.";
                return Page();
            }

            // Validate guest exists
            var guestExists = await _db.Guests.AnyAsync(g => g.Id == GuestId);
            if (!guestExists)
            {
                ErrorMessage = "Guest not found.";
                return Page();
            }

            // Prevent duplicate booking (same guest on same event)
            var alreadyBooked = await _db.GuestBookings.AnyAsync(b => b.GuestId == GuestId && b.EventId == EventId);
            if (alreadyBooked)
            {
                ErrorMessage = "This guest is already booked onto this event.";
                return Page();
            }

            var booking = new GuestBooking
            {
                GuestId = GuestId,
                EventId = EventId,
                HasAttended = false
            };

            _db.GuestBookings.Add(booking);
            await _db.SaveChangesAsync();

            return RedirectToPage("/Events/Details", new { id = EventId });
        }
    }
}
