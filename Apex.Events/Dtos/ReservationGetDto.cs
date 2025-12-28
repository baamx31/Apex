using System.Text.Json.Serialization;

namespace Apex.Events.Dtos
{
    
    public class ReservationGetDto
    {
        [JsonPropertyName("reference")]
        public string Reference { get; set; } = string.Empty;

        [JsonPropertyName("eventDate")]
        public DateTime EventDate { get; set; }

        [JsonPropertyName("venueCode")]
        public string VenueCode { get; set; } = string.Empty;

        [JsonPropertyName("whenMade")]
        public DateTime WhenMade { get; set; }

        [JsonPropertyName("venue")]
        public VenueFromVenuesApiDto Venue { get; set; } = new();
    }

    public class VenueFromVenuesApiDto
    {
        [JsonPropertyName("code")]
        public string Code { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;

        [JsonPropertyName("capacity")]
        public int Capacity { get; set; }
    }
}
