using Apex.Events.Data;
using Apex.Events.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Apex.Events.Pages.Guests
{
    [Authorize(Roles = "Manager,TeamLeader")]
    public class DeleteModel : PageModel
    {
        private readonly EventsDbContext _db;

        public Guest? Guest { get; set; }

        public DeleteModel(EventsDbContext db)
        {
            _db = db;
        }

        public IActionResult OnGet(int id)
        {
            Guest = _db.Guests.AsNoTracking().FirstOrDefault(g => g.Id == id);
            if (Guest == null) return NotFound();
            return Page();
        }

        public IActionResult OnPost(int id)
        {
            var guest = _db.Guests.FirstOrDefault(g => g.Id == id);
            if (guest == null) return NotFound();

            var bookings = _db.GuestBookings.Where(b => b.GuestId == id).ToList();
            if (bookings.Count > 0)
                _db.GuestBookings.RemoveRange(bookings);

            _db.Guests.Remove(guest);
            _db.SaveChanges();

            return RedirectToPage("Index");
        }
    }
}
