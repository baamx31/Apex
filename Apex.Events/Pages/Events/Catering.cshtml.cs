using Apex.Events.Data;
using Apex.Events.Dtos;
using Apex.Events.Models;
using Apex.Events.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Apex.Events.Pages.Events
{
    public class CateringModel : PageModel
    {
        private readonly EventsDbContext _db;
        private readonly ICateringService _catering;

        public CateringModel(EventsDbContext db, ICateringService catering)
        {
            _db = db;
            _catering = catering;
        }

        public EventPost Event { get; set; } = null!;
        public List<CateringMenuDto> Menus { get; set; } = new();
        public CateringBookingDto? CurrentBooking { get; set; }

        [BindProperty]
        public int SelectedMenuId { get; set; }

        [BindProperty]
        public int Quantity { get; set; } = 1;

        public string? FormError { get; set; }
        public string? ServiceError { get; set; }

        private async Task LoadAsync(int id)
        {
            var ev = await _db.Events
                .Include(e => e.EventType)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (ev == null)
                throw new InvalidOperationException("Event not found");

            Event = ev;

            try
            {
                Menus = await _catering.ListMenusAsync();

                // Find an active catering booking for this event (ClientReferenceId = EventId)
                var bookings = await _catering.ListBookingsAsync();
                CurrentBooking = bookings
                    .Where(b => b.ClientReferenceId == id && !b.IsCancelled)
                    .OrderByDescending(b => b.OrderedAt)
                    .FirstOrDefault();
            }
            catch
            {
                ServiceError = "Catering service is not available. Make sure Apex.Catering is running.";
                Menus = new List<CateringMenuDto>();
                CurrentBooking = null;
            }
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            await LoadAsync(id);
            return Page();
        }

        public async Task<IActionResult> OnPostBookAsync(int id)
        {
            await LoadAsync(id);

            if (SelectedMenuId <= 0)
            {
                FormError = "Please select a menu.";
                return Page();
            }

            if (Quantity < 1)
            {
                FormError = "Quantity must be at least 1.";
                return Page();
            }

            if (!string.IsNullOrWhiteSpace(ServiceError))
                return Page();

            var bookingId = await _catering.CreateBookingAsync(new CreateCateringBookingDto
            {
                ClientReferenceId = id,
                MenuId = SelectedMenuId,
                Quantity = Quantity
            });

            if (bookingId == null)
            {
                FormError = "Booking failed. Please try again.";
                return Page();
            }

            return RedirectToPage(new { id });
        }

        public async Task<IActionResult> OnPostUpdateAsync(int id, int bookingId, int quantity)
        {
            await LoadAsync(id);

            if (quantity < 1)
            {
                FormError = "Quantity must be at least 1.";
                return Page();
            }

            if (!string.IsNullOrWhiteSpace(ServiceError))
                return Page();

            var ok = await _catering.UpdateBookingQuantityAsync(bookingId, quantity);
            if (!ok)
            {
                FormError = "Update failed. Please try again.";
                return Page();
            }

            return RedirectToPage(new { id });
        }

        public async Task<IActionResult> OnPostCancelAsync(int id, int bookingId)
        {
            await LoadAsync(id);

            if (!string.IsNullOrWhiteSpace(ServiceError))
                return Page();

            await _catering.CancelBookingAsync(bookingId);
            return RedirectToPage(new { id });
        }

        public async Task<IActionResult> OnPostChangeMenuAsync(int id, int currentBookingId, int menuId, int quantity)
        {
            await LoadAsync(id);

            if (menuId <= 0)
            {
                FormError = "Please select a menu.";
                return Page();
            }

            if (quantity < 1)
            {
                FormError = "Quantity must be at least 1.";
                return Page();
            }

            if (!string.IsNullOrWhiteSpace(ServiceError))
                return Page();

            // No direct API to change menu, so cancel the old booking and create a new one
            await _catering.CancelBookingAsync(currentBookingId);

            var newId = await _catering.CreateBookingAsync(new CreateCateringBookingDto
            {
                ClientReferenceId = id,
                MenuId = menuId,
                Quantity = quantity
            });

            if (newId == null)
            {
                FormError = "Menu change failed. Your previous booking was cancelled, but the new booking could not be created.";
                return Page();
            }

            return RedirectToPage(new { id });
        }
    }
}
