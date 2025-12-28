namespace Apex.Catering.Dtos
{
    public class CreateBookingDto
    {
        public int ClientReferenceId { get; set; }
        public int MenuId { get; set; }
        public int Quantity { get; set; }
    }

    public class UpdateBookingDto
    {
        public int Quantity { get; set; }
    }

    public class BookingCreatedResponse
    {
        public int FoodBookingId { get; set; }
        public BookingCreatedResponse(int id)
        {
            FoodBookingId = id;
        }
    }

    public class BookingDto
    {
        public int Id { get; set; }
        public int ClientReferenceId { get; set; }
        public int Quantity { get; set; }
        public DateTime OrderedAt { get; set; }
        public bool IsCancelled { get; set; }

        public MenuDto Menu { get; set; } = null!;
    }
}
