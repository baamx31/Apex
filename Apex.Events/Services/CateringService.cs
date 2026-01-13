using System.Net.Http.Json;
using Apex.Events.Dtos;

namespace Apex.Events.Services
{
    public class CateringService : ICateringService
    {
        private readonly HttpClient _http;

        public CateringService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<CateringMenuDto>> ListMenusAsync()
        {
            var menus = await _http.GetFromJsonAsync<List<CateringMenuDto>>("api/Menus");
            return menus ?? new List<CateringMenuDto>();
        }

        public async Task<List<CateringBookingDto>> ListBookingsAsync()
        {
            var bookings = await _http.GetFromJsonAsync<List<CateringBookingDto>>("api/Bookings");
            return bookings ?? new List<CateringBookingDto>();
        }

        public async Task<CateringBookingDto?> GetBookingAsync(int id)
        {
            var res = await _http.GetAsync($"api/Bookings/{id}");
            if (!res.IsSuccessStatusCode) return null;

            return await res.Content.ReadFromJsonAsync<CateringBookingDto>();
        }

        public async Task<int?> CreateBookingAsync(CreateCateringBookingDto dto)
        {
            var res = await _http.PostAsJsonAsync("api/Bookings", dto);
            if (!res.IsSuccessStatusCode) return null;

            var created = await res.Content.ReadFromJsonAsync<CateringBookingCreatedResponse>();
            return created?.FoodBookingId;
        }

        public async Task<bool> UpdateBookingQuantityAsync(int id, int quantity)
        {
            var res = await _http.PutAsJsonAsync($"api/Bookings/{id}", new UpdateCateringBookingDto { Quantity = quantity });
            return res.IsSuccessStatusCode;
        }

        public async Task<bool> CancelBookingAsync(int id)
        {
            var res = await _http.DeleteAsync($"api/Bookings/{id}");
            return res.IsSuccessStatusCode;
        }
    }
}
