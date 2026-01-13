using Apex.Events.Dtos;

namespace Apex.Events.Services
{
    public interface ICateringService
    {
        Task<List<CateringMenuDto>> ListMenusAsync();
        Task<List<CateringBookingDto>> ListBookingsAsync();
        Task<CateringBookingDto?> GetBookingAsync(int id);
        Task<int?> CreateBookingAsync(CreateCateringBookingDto dto);
        Task<bool> UpdateBookingQuantityAsync(int id, int quantity);
        Task<bool> CancelBookingAsync(int id);
    }
}
