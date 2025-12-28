namespace Apex.Catering.Dtos;

public class MenuDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public IEnumerable<FoodItemDto> Items { get; set; } = new List<FoodItemDto>();
}

public record CreateMenuDto(string Title);
