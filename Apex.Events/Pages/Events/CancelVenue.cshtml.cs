using Apex.Events.Data;
using Apex.Events.Models;
using Apex.Events.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Apex.Events.Pages.Events
{
    public class CancelVenueModel : PageModel
    {
        private readonly EventsDbContext _db;
        private readonly IVenueService _venueService;

        public CancelVenueModel(EventsDbContext db, IVenueService venueService)
        {
            _db = db;
            _venueService = venueService;
        }

        public EventPost? Event { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var ev = await _db.Events
                .Include(e => e.EventType)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (ev == null) return NotFound();
            if (string.IsNullOrWhiteSpace(ev.VenueReservationReference))
                return RedirectToPage("/Events/Details", new { id });

            Event = ev;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var ev = await _db.Events.FirstOrDefaultAsync(e => e.Id == id);
            if (ev == null) return NotFound();

            if (!string.IsNullOrWhiteSpace(ev.VenueReservationReference))
            {
                await _venueService.CancelReservation(ev.VenueReservationReference);
            }

            ev.VenueReservationReference = null;
            ev.VenueCode = null;
            ev.VenueName = null;

            await _db.SaveChangesAsync();

            return RedirectToPage("/Events/Details", new { id });
        }
    }
}
