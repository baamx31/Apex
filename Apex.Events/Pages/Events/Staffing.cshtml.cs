using Apex.Events.Data;
using Apex.Events.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StaffEntity = Apex.Events.Models.Staff;

namespace Apex.Events.Pages.Events
{
    public class StaffingModel : PageModel
    {
        private readonly EventsDbContext _db;

        public StaffingModel(EventsDbContext db) => _db = db;

        public EventPost Event { get; set; } = null!;
        public List<StaffEntity> AllStaff { get; set; } = new();
        public List<StaffEntity> AssignedStaff { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public int Id { get; set; } // EventId

        [BindProperty]
        public int? StaffId { get; set; }

        public bool HasFirstAider => AssignedStaff.Any(s => s.IsFirstAider);

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Id = id;
            await LoadPageDataAsync(id);
            if (Event == null) return NotFound();
            return Page();
        }

        [Authorize(Roles = "Manager,TeamLeader")]
        public async Task<IActionResult> OnPostAddAsync()
        {
            await LoadPageDataAsync(Id);
            if (Event == null) return NotFound();

            if (!StaffId.HasValue)
            {
                ModelState.AddModelError(string.Empty, "Please select a staff member.");
                return Page();
            }

            var staffExists = await _db.Staff.AnyAsync(s => s.Id == StaffId.Value);
            if (!staffExists)
            {
                ModelState.AddModelError(string.Empty, "Selected staff not found.");
                return Page();
            }

            var already = await _db.EventStaff.AnyAsync(es => es.EventId == Id && es.StaffId == StaffId.Value);
            if (!already)
            {
                _db.EventStaff.Add(new EventStaff { EventId = Id, StaffId = StaffId.Value });
                await _db.SaveChangesAsync();
            }

            return RedirectToPage(new { id = Id });
        }

        [Authorize(Roles = "Manager,TeamLeader")]
        public async Task<IActionResult> OnPostRemoveAsync(int staffId)
        {
            var row = await _db.EventStaff.FirstOrDefaultAsync(es => es.EventId == Id && es.StaffId == staffId);
            if (row != null)
            {
                _db.EventStaff.Remove(row);
                await _db.SaveChangesAsync();
            }

            return RedirectToPage(new { id = Id });
        }

        private async Task LoadPageDataAsync(int eventId)
        {
            var ev = await _db.Events
                .Include(e => e.EventType)
                .Include(e => e.EventStaffs)
                    .ThenInclude(es => es.Staff)
                .FirstOrDefaultAsync(e => e.Id == eventId);

            if (ev == null)
            {
                Event = null!;
                return;
            }

            Event = ev;
            AssignedStaff = ev.EventStaffs.Select(es => es.Staff).OrderBy(s => s.Name).ToList();
            AllStaff = await _db.Staff.AsNoTracking().OrderBy(s => s.Name).ToListAsync();
        }
    }
}
