using Apex.Events.Data;
using Apex.Events.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StaffEntity = Apex.Events.Models.Staff;

namespace Apex.Events.Pages.Staff
{
    public class DetailsModel : PageModel
    {
        private readonly EventsDbContext _db;

        public DetailsModel(EventsDbContext db) => _db = db;

        public StaffEntity StaffMember { get; set; } = null!;
        public List<EventPost> AssignedEvents { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var staff = await _db.Staff
                .Include(s => s.EventStaffs)
                    .ThenInclude(es => es.Event)
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id);

            if (staff == null) return NotFound();

            StaffMember = staff;

            AssignedEvents = staff.EventStaffs
                .Select(es => es.Event)
                .OrderBy(e => e.Date)
                .ToList();

            return Page();
        }
    }
}
