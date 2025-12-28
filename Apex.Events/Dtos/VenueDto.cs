using System.Text.Json.Serialization;

namespace Apex.Events.Dtos
{
    public class VenueDto
    {
        [JsonPropertyName("code")]
        public string? Code { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("description")]
        public string? Description { get; set; }

        [JsonPropertyName("capacity")]
        public int? Capacity { get; set; }

        [JsonPropertyName("date")]
        public DateTime? Date { get; set; }

        [JsonPropertyName("costPerHour")]
        public decimal? CostPerHour { get; set; }

        [JsonIgnore]
        public string DisplayName => $"{Name} ({Code})";

        [JsonIgnore]
        public string DisplayDate => Date?.ToString("dd/MM/yyyy") ?? "unknown date";
    }
}
