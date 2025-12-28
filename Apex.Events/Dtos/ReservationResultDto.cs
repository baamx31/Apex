namespace Apex.Events.Dtos
{
    public class ReservationResultDto
    {
        public string Reference { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public string VenueCode { get; set; } = string.Empty;

        public string VenueName { get; set; } = string.Empty;
        public string VenueDescription { get; set; } = string.Empty;
        public int VenueCapacity { get; set; }
        public DateTime WhenMade { get; set; }
    }
}
