using Apex.Events.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StaffEntity = Apex.Events.Models.Staff;

namespace Apex.Events.Pages.Staff
{
    public class CreateModel : PageModel
    {
        private readonly EventsDbContext _db;

        public CreateModel(EventsDbContext db) => _db = db;

        [BindProperty]
        public StaffEntity Input { get; set; } = new();

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            _db.Staff.Add(Input);
            await _db.SaveChangesAsync();

            return RedirectToPage("Index");
        }
    }
}
