using Apex.Events.Data;
using Apex.Events.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Apex.Events.Pages.Events;

public class EditModel : PageModel
{
    private readonly EventsDbContext _db;

    [BindProperty]
    public EventPostDto Input { get; set; } = new();

    public DateTime OriginalDate { get; set; }
    public string OriginalTypeName { get; set; } = "";

    public EditModel(EventsDbContext db) => _db = db;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var ev = await _db.Events
            .Include(e => e.EventType)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (ev == null) return NotFound();

        Input.Id = ev.Id;
        Input.Title = ev.Title;
        Input.Location = ev.Location;
        Input.Date = ev.Date;
        Input.EventTypeId = ev.EventTypeId;

        OriginalDate = ev.Date;
        OriginalTypeName = ev.EventType.Name;

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        var ev = await _db.Events.FirstOrDefaultAsync(e => e.Id == Input.Id);
        if (ev == null) return NotFound();

        // ICA: cannot edit date/type
        ev.Title = Input.Title;
        ev.Location = Input.Location;

        await _db.SaveChangesAsync();
        return RedirectToPage("Details", new { id = ev.Id });
    }
}
