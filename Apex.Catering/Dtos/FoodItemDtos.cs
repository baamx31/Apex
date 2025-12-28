namespace Apex.Catering.Dtos;

public record FoodItemDto(int Id, string Name, decimal Price, string? Description);
public record CreateFoodItemDto(string Name, decimal Price, string? Description);
public record UpdateFoodItemDto(string Name, decimal Price, string? Description);
