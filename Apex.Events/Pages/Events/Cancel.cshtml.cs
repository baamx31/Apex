using Apex.Events.Data;
using Apex.Events.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Apex.Events.Models;

namespace Apex.Events.Pages.Events
{
    public class CancelModel : PageModel
    {
        private readonly EventsDbContext _db;
        private readonly IVenueService _venues;

        public CancelModel(EventsDbContext db, IVenueService venues)
        {
            _db = db;
            _venues = venues;
        }

        public EventPost Event { get; set; } = null!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var ev = await _db.Events.FirstOrDefaultAsync(e => e.Id == id);
            if (ev == null) return NotFound();

            Event = ev;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var ev = await _db.Events
                .Include(e => e.EventStaffs)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (ev == null) return NotFound();

            if (ev.IsCancelled)
                return RedirectToPage("Details", new { id });

            // 1) Release venue reservation if we have a reference
            if (!string.IsNullOrWhiteSpace(ev.VenueReservationReference))
            {
                // best-effort cancel (don’t crash if Venues is down)
                try
                {
                    await _venues.CancelReservation(ev.VenueReservationReference);
                }
                catch { /* ignore */ }

                ev.VenueReservationReference = null;
                ev.VenueCode = null;
                ev.VenueName = null;
            }

            // 2) Remove staffing rows (free staff)
            if (ev.EventStaffs.Count > 0)
            {
                _db.EventStaff.RemoveRange(ev.EventStaffs);
            }

            // 3) Soft-cancel event
            ev.IsCancelled = true;
            ev.CancelledAt = DateTime.Now;

            await _db.SaveChangesAsync();

            return RedirectToPage("Details", new { id });
        }
    }
}
