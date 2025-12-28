using Apex.Events.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Apex.Events.Pages.Events;

public class IndexModel : PageModel
{
    private readonly EventsDbContext _db;

    public List<EventRowVm> Events { get; set; } = new();

    public IndexModel(EventsDbContext db) => _db = db;

    public async Task OnGetAsync()
    {
        Events = await _db.Events
            .AsNoTracking()
            .Include(e => e.EventType)
            .Include(e => e.GuestBookings)
            .Include(e => e.EventStaffs)
                .ThenInclude(es => es.Staff)
            .Select(e => new EventRowVm
            {
                Id = e.Id,
                Title = e.Title,
                Date = e.Date,
                Location = e.Location,
                EventTypeName = e.EventType.Name,
                VenueName = e.VenueName,
                IsCancelled = e.IsCancelled,
                GuestCount = e.GuestBookings.Count,
                HasFirstAider = e.EventStaffs.Any(es => es.Staff.IsFirstAider)
            })
            .OrderBy(e => e.Date)
            .ToListAsync();
    }

    public class EventRowVm
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public DateTime Date { get; set; }
        public string Location { get; set; } = "";
        public string EventTypeName { get; set; } = "";
        public string? VenueName { get; set; }
        public bool IsCancelled { get; set; }
        public int GuestCount { get; set; }
        public bool HasFirstAider { get; set; }
    }
}
