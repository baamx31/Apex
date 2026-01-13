using Apex.Events.Data;
using Apex.Events.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StaffModel = Apex.Events.Models.Staff;
using Apex.Events.Dtos;
using Apex.Events.Services;

namespace Apex.Events.Pages.Events
{
    public class DetailsModel : PageModel
    {
        private readonly EventsDbContext _db;
        private readonly ICateringService _catering;

        public DetailsModel(EventsDbContext db, ICateringService catering)
        {
            _db = db;
            _catering = catering;
        }

        public EventPost Event { get; set; } = null!;
        public CateringBookingDto? CateringBooking { get; set; }
        public string? CateringError { get; set; }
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

            // Load catering booking (if Catering service is running)
            try
            {
                var bookings = await _catering.ListBookingsAsync();
                CateringBooking = bookings
                    .Where(b => b.ClientReferenceId == id && !b.IsCancelled)
                    .OrderByDescending(b => b.OrderedAt)
                    .FirstOrDefault();
            }
            catch
            {
                CateringError = "Catering service is not available. Make sure Apex.Catering is running.";
            }

            return Page();
        }
    }
}