using Apex.Events.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StaffEntity = Apex.Events.Models.Staff;

namespace Apex.Events.Pages.Staff
{
    public class IndexModel : PageModel
    {
        private readonly EventsDbContext _db;

        public List<StaffEntity> StaffList { get; set; } = new();

        public IndexModel(EventsDbContext db) => _db = db;

        public async Task OnGetAsync()
        {
            StaffList = await _db.Staff
                .AsNoTracking()
                .OrderBy(s => s.Name)
                .ToListAsync();
        }
    }
}
