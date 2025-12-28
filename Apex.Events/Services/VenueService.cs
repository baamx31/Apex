using System.Globalization;
using System.Net.Http.Json;
using Apex.Events.Dtos;

namespace Apex.Events.Services
{
    public class VenueService : IVenueService
    {
        private readonly HttpClient _http;

        public VenueService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<AvailabilityDto>> GetAvailability(DateTime beginDate, string eventTypeId, DateTime? endDate = null)
        {
            var begin = beginDate.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            var url = $"api/Availability?eventType={Uri.EscapeDataString(eventTypeId)}&beginDate={Uri.EscapeDataString(begin)}";

            if (endDate.HasValue)
            {
                var end = endDate.Value.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                url += $"&endDate={Uri.EscapeDataString(end)}";
            }

            var list = await _http.GetFromJsonAsync<List<AvailabilityDto>>(url);
            return list ?? new List<AvailabilityDto>();
        }

        public async Task<ReservationGetDto?> CreateReservation(DateTime eventDate, string venueCode)
        {
            var payload = new ReservationPostDto
            {
                EventDate = eventDate.Date,
                VenueCode = venueCode
            };

            var res = await _http.PostAsJsonAsync("api/Reservations", payload);
            if (!res.IsSuccessStatusCode) return null;

            return await res.Content.ReadFromJsonAsync<ReservationGetDto>();
        }

        public async Task<ReservationGetDto?> CancelReservation(string reference)
        {
            var res = await _http.DeleteAsync($"api/Reservations/{Uri.EscapeDataString(reference)}");
            if (!res.IsSuccessStatusCode) return null;

            return await res.Content.ReadFromJsonAsync<ReservationGetDto>();
        }
    }
}
