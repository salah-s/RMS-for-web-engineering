using System.ComponentModel.DataAnnotations;

namespace SalahProject.DTOs;

public class CreateMenuItemDto
{
    [Required]
    [StringLength(150, MinimumLength = 3)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [Required]
    [Range(0.01, 10000)]
    public decimal Price { get; set; }

    public bool IsAvailable { get; set; } = true;

    public string? ImageUrl { get; set; }

    [Required]
    public int RestaurantId { get; set; }

    [Required]
    public int CategoryId { get; set; }
}
