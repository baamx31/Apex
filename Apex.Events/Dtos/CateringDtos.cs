namespace Apex.Events.Dtos
{

    public record CateringFoodItemDto(int Id, string Name, decimal Price, string? Description);

    public class CateringMenuDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public IEnumerable<CateringFoodItemDto> Items { get; set; } = new List<CateringFoodItemDto>();
    }

    public class CateringBookingDto
    {
        public int Id { get; set; }
        public int ClientReferenceId { get; set; }   // EventId
        public int Quantity { get; set; }
        public DateTime OrderedAt { get; set; }
        public bool IsCancelled { get; set; }

        public CateringMenuDto Menu { get; set; } = new();
    }

    public class CreateCateringBookingDto
    {
        public int ClientReferenceId { get; set; }
        public int MenuId { get; set; }
        public int Quantity { get; set; }
    }

    public class UpdateCateringBookingDto
    {
        public int Quantity { get; set; }
    }

    // Catering service returns: { "foodBookingId": 123 }
    public class CateringBookingCreatedResponse
    {
        public int FoodBookingId { get; set; }
    }
}
