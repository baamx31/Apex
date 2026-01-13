using Apex.Events.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StaffEntity = Apex.Events.Models.Staff;

namespace Apex.Events.Pages.Staff
{
    [Authorize(Roles = "Manager")]
    public class EditModel : PageModel
    {
        private readonly EventsDbContext _db;

        private static readonly HashSet<string> AllowedRoles = new(StringComparer.OrdinalIgnoreCase)
        {
            "Manager",
            "TeamLeader"
        };

        public EditModel(EventsDbContext db) => _db = db;

        [BindProperty]
        public StaffEntity Input { get; set; } = new();

        public List<SelectListItem> RoleOptions { get; } = new()
        {
            new SelectListItem { Text = "Manager", Value = "Manager" },
            new SelectListItem { Text = "Team Leader", Value = "TeamLeader" }
        };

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

            if (string.IsNullOrWhiteSpace(Input.Role) || !AllowedRoles.Contains(Input.Role))
            {
                ModelState.AddModelError("Input.Role", "Role must be either Manager or Team Leader.");
                return Page();
            }

            var staff = await _db.Staff.FirstOrDefaultAsync(s => s.Id == Input.Id);
            if (staff == null) return NotFound();

            staff.Name = Input.Name;
            staff.Email = Input.Email;
            staff.Role = Input.Role;
            staff.IsFirstAider = Input.IsFirstAider;

            await _db.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
