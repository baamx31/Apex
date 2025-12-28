using Apex.Events.Data;
using Apex.Events.Dtos;
using Apex.Events.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Apex.Events.Pages.Events
{
    public class ReserveVenueModel : PageModel
    {
        private readonly EventsDbContext _db;
        private readonly IVenueService _venues;

        public ReserveVenueModel(EventsDbContext db, IVenueService venues)
        {
            _db = db;
            _venues = venues;
        }

        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }

        public Apex.Events.Models.EventPost Event { get; set; } = null!;

        public List<AvailabilityDto> AvailableVenues { get; set; } = new();

        [BindProperty]
        public string? SelectedVenueCode { get; set; }

        public string? ErrorMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Id = id;

            Event = await _db.Events
                .Include(e => e.EventType)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (Event == null) return NotFound();

            // 1) Try exact date
            AvailableVenues = await _venues.GetAvailability(Event.Date, Event.EventTypeId);

            // 2) If empty, try next 30 days (Venues API supports endDate)
            if (AvailableVenues.Count == 0)
            {
                var end = Event.Date.AddDays(30);
                var range = await _venues.GetAvailability(Event.Date, Event.EventTypeId, end);

                // show distinct venues
                AvailableVenues = range
                    .GroupBy(x => x.Code)
                    .Select(g => g.First())
                    .OrderBy(x => x.Name)
                    .ToList();

                if (AvailableVenues.Count == 0)
                {
                    ErrorMessage =
                        "No venues available on this date. Also none found in the next 30 days. " +
                        "Make sure your event date is within the seeded availability window of Apex.Venues (it starts ~2 months from today).";
                }
                else
                {
                    ErrorMessage = "No venues available on the exact date. Showing venues available within the next 30 days.";
                }
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            Id = id;

            Event = await _db.Events
                .Include(e => e.EventType)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (Event == null) return NotFound();

            // keep dropdown on postback
            AvailableVenues = await _venues.GetAvailability(Event.Date, Event.EventTypeId);

            if (string.IsNullOrWhiteSpace(SelectedVenueCode))
            {
                ErrorMessage = "Please select a venue.";
                return Page();
            }

            var res = await _venues.CreateReservation(Event.Date, SelectedVenueCode);
            if (res == null)
            {
                ErrorMessage = "Reservation failed (Venues API rejected the booking or venue not available).";
                return Page();
            }

            // Save into Event
            Event.VenueCode = res.VenueCode;
            Event.VenueName = res.Venue.Name;
            Event.VenueReservationReference = res.Reference;

            await _db.SaveChangesAsync();
            return RedirectToPage("Details", new { id = Event.Id });
        }
    }
}
