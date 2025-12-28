using Apex.Events.Data;
using Apex.Events.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Apex.Events.Pages.Guests
{
    public class DetailsModel : PageModel
    {
        private readonly EventsDbContext _db;

        public Guest? Guest { get; set; }
        public List<GuestBooking> Bookings { get; set; } = new();

        public DetailsModel(EventsDbContext db)
        {
            _db = db;
        }

        public IActionResult OnGet(int id)
        {
            Guest = _db.Guests.FirstOrDefault(g => g.Id == id);
            if (Guest == null) return NotFound();

            Bookings = _db.GuestBookings
                .Where(b => b.GuestId == id)
                .Include(b => b.Event)
                .AsNoTracking()
                .ToList();

            return Page();
        }
    }
}
