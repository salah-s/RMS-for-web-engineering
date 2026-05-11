namespace SalahProject.DTOs;

public class MenuCategoryReadDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int RestaurantId { get; set; }
    public int MenuItemCount { get; set; }
}
