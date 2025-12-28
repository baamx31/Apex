using Apex.Events.Data;
using Apex.Events.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Apex.Events.Pages.Guests
{
    public class CreateModel : PageModel
    {
        private readonly EventsDbContext _db;

        [BindProperty]
        public Guest Input { get; set; } = new();

        public CreateModel(EventsDbContext db)
        {
            _db = db;
        }

        public void OnGet() { }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            _db.Guests.Add(Input);
            _db.SaveChanges();

            return RedirectToPage("Index");
        }
    }
}
