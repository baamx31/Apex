namespace Apex.Catering.Models;

public class FoodBooking
{
    public int Id { get; set; }
    public int ClientReferenceId { get; set; }
    public int MenuId { get; set; }
    public Menu Menu { get; set; } = null!;
    public int Quantity { get; set; }
    public DateTime OrderedAt { get; set; } = DateTime.UtcNow;
    public bool IsCancelled { get; set; } = false;
}
