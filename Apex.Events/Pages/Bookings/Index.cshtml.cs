using Apex.Events.Data;
using Apex.Events.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Apex.Events.Pages.Bookings
{
    public class IndexModel : PageModel
    {
        private readonly EventsDbContext _db;

        public List<GuestBooking> Bookings { get; set; } = new();

        public IndexModel(EventsDbContext db)
        {
            _db = db;
        }

        public async Task OnGetAsync()
        {
            Bookings = await _db.GuestBookings
                .Include(b => b.Guest)
                .Include(b => b.Event)
                    .ThenInclude(e => e.EventType)
                .AsNoTracking()
                .OrderByDescending(b => b.Event.Date)
                .ToListAsync();
        }
        public static bool CanCancel(GuestBooking b)
        {
            return !b.Event.IsCancelled && b.Event.Date.Date >= DateTime.Today;
        }
    }
}
