using Apex.Events.Dtos;

namespace Apex.Events.Services
{
    public interface IVenueService
    {
        Task<List<AvailabilityDto>> GetAvailability(DateTime beginDate, string eventTypeId, DateTime? endDate = null);
        Task<ReservationGetDto?> CreateReservation(DateTime eventDate, string venueCode);
        Task<ReservationGetDto?> CancelReservation(string reference);
    }
}
