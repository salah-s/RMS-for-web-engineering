using System.ComponentModel.DataAnnotations;

namespace SalahProject.DTOs;

public class UpdateMenuItemDto
{
    [StringLength(150, MinimumLength = 3)]
    public string? Name { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }

    [Range(0.01, 10000)]
    public decimal? Price { get; set; }

    public bool? IsAvailable { get; set; }

    public string? ImageUrl { get; set; }

    public int? CategoryId { get; set; }
}
