using System.ComponentModel.DataAnnotations;

namespace Apex.Events.Models
{
    public class EventPost
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        [Required]
        public DateTime Date { get; set; }

        public string Location { get; set; } = string.Empty;

        [Required, StringLength(3)]
        public string EventTypeId { get; set; } = string.Empty;

        public EventType EventType { get; set; } = null!;

        public string? VenueCode { get; set; }
        public string? VenueName { get; set; }

        public string? VenueReservationReference { get; set; }

        public bool IsCancelled { get; set; }
        public DateTime? CancelledAt { get; set; }

        public ICollection<GuestBooking> GuestBookings { get; set; } = new List<GuestBooking>();

        public ICollection<EventStaff> EventStaffs { get; set; } = new List<EventStaff>();
    }
}
