using Apex.Events.Data;
using Apex.Events.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Apex.Events.Pages.Guests
{
    public class IndexModel : PageModel
    {
        private readonly EventsDbContext _db;

        public List<Guest> Guests { get; set; } = new();

        public IndexModel(EventsDbContext db)
        {
            _db = db;
        }

        public void OnGet()
        {
            Guests = _db.Guests.AsNoTracking().ToList();
        }
    }
}
