namespace Apex.Events.Models
{
    public class EventStaff
    {
        public int EventId { get; set; }
        public EventPost Event { get; set; } = null!;

        public int StaffId { get; set; }
        public Staff Staff { get; set; } = null!;
    }
}
