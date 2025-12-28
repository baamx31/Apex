namespace Apex.Catering.Models;

public class Menu
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public ICollection<MenuFoodItem> MenuFoodItems { get; set; } = new List<MenuFoodItem>();

}
