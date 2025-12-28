using Apex.Events.Data;
using Apex.Events.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StaffModel = Apex.Events.Models.Staff;

namespace Apex.Events.Pages.Events
{
    public class DetailsModel : PageModel
    {
        private readonly EventsDbContext _db;

        public DetailsModel(EventsDbContext db)
        {
            _db = db;
        }

        public EventPost Event { get; set; } = null!;
        public List<GuestBooking> GuestBookings { get; set; } = new();
        public List<StaffModel> StaffAssigned { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var ev = await _db.Events
                .Include(e => e.EventType)
                .Include(e => e.GuestBookings)
                    .ThenInclude(gb => gb.Guest)
                .Include(e => e.EventStaffs)
                    .ThenInclude(es => es.Staff)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (ev == null) return NotFound();

            Event = ev;
            GuestBookings = ev.GuestBookings.ToList();
            StaffAssigned = ev.EventStaffs.Select(es => es.Staff).ToList();

            return Page();
        }
    }
}
