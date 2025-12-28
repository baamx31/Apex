namespace Apex.Events.Dtos
{
    public class EventPostDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public DateTime Date { get; set; }
        public string Location { get; set; } = "";

        public string EventTypeId { get; set; } = "";
        public string EventTypeName { get; set; } = "";

        public string? VenueCode { get; set; }
        public string? VenueName { get; set; }
    }
}
