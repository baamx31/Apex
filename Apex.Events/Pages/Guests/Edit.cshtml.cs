using Apex.Events.Data;
using Apex.Events.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Apex.Events.Pages.Guests
{
    public class EditModel : PageModel
    {
        private readonly EventsDbContext _db;

        [BindProperty]
        public Guest? Guest { get; set; }

        public EditModel(EventsDbContext db)
        {
            _db = db;
        }

        public IActionResult OnGet(int id)
        {
            Guest = _db.Guests.FirstOrDefault(g => g.Id == id);
            if (Guest == null) return NotFound();
            return Page();
        }

        public IActionResult OnPost()
        {
            if (Guest == null) return NotFound();
            if (!ModelState.IsValid) return Page();

            var g = _db.Guests.FirstOrDefault(x => x.Id == Guest.Id);
            if (g == null) return NotFound();

            g.Name = Guest.Name;
            g.Email = Guest.Email;

            _db.SaveChanges();
            return RedirectToPage("Index");
        }
    }
}
