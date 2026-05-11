using System.ComponentModel.DataAnnotations;

namespace SalahProject.DTOs;

public class CreateMenuCategoryDto
{
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string Name { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Description { get; set; }

    [Required]
    public int RestaurantId { get; set; }
}
