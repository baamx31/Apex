using Apex.Events.Data;
using Apex.Events.Dtos;
using Apex.Events.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Apex.Events.Pages.Events
{
    public class CreateModel : PageModel
    {
        private readonly EventsDbContext _db;

        [BindProperty]
        public EventPostDto Input { get; set; } = new();

        public List<EventType> EventTypes { get; set; } = new();

        public CreateModel(EventsDbContext db)
        {
            _db = db;
        }

        public void OnGet()
        {
            EventTypes = _db.EventTypes.AsNoTracking().ToList();
        }

        public IActionResult OnPost()
        {
            EventTypes = _db.EventTypes.AsNoTracking().ToList();

            if (!ModelState.IsValid)
                return Page();

            // EventTypeId is string now (CON/MET/PTY/WED)
            if (string.IsNullOrWhiteSpace(Input.EventTypeId))
            {
                ModelState.AddModelError(string.Empty, "Please select an Event Type.");
                return Page();
            }

            var newEvent = new EventPost
            {
                Title = Input.Title,
                Date = Input.Date,
                Location = Input.Location,
                EventTypeId = Input.EventTypeId
            };

            _db.Events.Add(newEvent);
            _db.SaveChanges();

            return RedirectToPage("Index");
        }
    }
}
