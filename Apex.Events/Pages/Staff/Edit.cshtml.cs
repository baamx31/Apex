using Apex.Events.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StaffEntity = Apex.Events.Models.Staff;

namespace Apex.Events.Pages.Staff
{
    public class EditModel : PageModel
    {
        private readonly EventsDbContext _db;

        public EditModel(EventsDbContext db) => _db = db;

        [BindProperty]
        public StaffEntity Input { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var staff = await _db.Staff.FindAsync(id);
            if (staff == null) return NotFound();

            Input = staff;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            var staff = await _db.Staff.FirstOrDefaultAsync(s => s.Id == Input.Id);
            if (staff == null) return NotFound();

            staff.Name = Input.Name;
            staff.Email = Input.Email;
            staff.IsFirstAider = Input.IsFirstAider;

            await _db.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
