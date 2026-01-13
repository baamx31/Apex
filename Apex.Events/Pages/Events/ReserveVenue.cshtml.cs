using System.Globalization;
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
        public string? SelectedVenue { get; set; }

        public string? ErrorMessage { get; set; }

        private async Task LoadAvailabilityAsync()
        {
            AvailableVenues = new List<AvailabilityDto>();
            ErrorMessage = null;

            var exactRange = await _venues.GetAvailability(Event.Date, Event.EventTypeId, Event.Date.AddDays(1));

            var exactDay = exactRange
                .Where(v => v.Date.Date == Event.Date.Date)
                .OrderBy(v => v.Name)
                .ThenBy(v => v.Date)
                .ToList();

            if (exactDay.Count > 0)
            {
                AvailableVenues = exactDay;
                return;
            }

            // ---- Fallback: next 30 days ----
            var end = Event.Date.AddDays(30);
            var range = await _venues.GetAvailability(Event.Date, Event.EventTypeId, end.AddDays(1));

            AvailableVenues = range
                .OrderBy(v => v.Date)
                .GroupBy(v => v.Code)
                .Select(g => g.First())
                .OrderBy(v => v.Name)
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

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Id = id;

            Event = await _db.Events
                .Include(e => e.EventType)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (Event == null) return NotFound();

            await LoadAvailabilityAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            Id = id;

            Event = await _db.Events
                .Include(e => e.EventType)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (Event == null) return NotFound();

            await LoadAvailabilityAsync();

            if (string.IsNullOrWhiteSpace(SelectedVenue))
            {
                ErrorMessage = "Please select a venue.";
                return Page();
            }

            var parts = SelectedVenue.Split('|', 2);
            if (parts.Length != 2)
            {
                ErrorMessage = "Invalid venue selection.";
                return Page();
            }

            var venueCode = parts[0];

            if (!DateTime.TryParse(parts[1], CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var selectedAvailabilityDate))
            {
                ErrorMessage = "Invalid venue date selection.";
                return Page();
            }

            var res = await _venues.CreateReservation(selectedAvailabilityDate, venueCode);
            if (res == null)
            {
                ErrorMessage = "Reservation failed (Venues API rejected the booking or venue not available).";
                return Page();
            }

            Event.VenueCode = res.VenueCode;
            Event.VenueName = res.Venue.Name;
            Event.VenueReservationReference = res.Reference;

            Event.Date = res.EventDate.Date;

            await _db.SaveChangesAsync();
            return RedirectToPage("Details", new { id = Event.Id });
        }
    }
}
