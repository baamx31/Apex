namespace Apex.Events.Models
{
    public class GuestBooking
    {
        public int Id { get; set; }

        public int GuestId { get; set; }
        public Guest Guest { get; set; } = null!;

        public int EventId { get; set; }
        public EventPost Event { get; set; } = null!;

        public bool HasAttended { get; set; }
    }
}
