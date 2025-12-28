namespace Apex.Catering.Models;

public class FoodItem
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public decimal Price { get; set; }
    public string? Description { get; set; }
    public ICollection<MenuFoodItem> MenuFoodItems { get; set; } = new List<MenuFoodItem>();
}
