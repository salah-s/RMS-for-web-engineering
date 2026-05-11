using System.ComponentModel.DataAnnotations;

namespace SalahProject.DTOs;

public class CreateReviewDto
{
    [Required]
    public int RestaurantId { get; set; }

    public int? OrderId { get; set; }

    [Required]
    [Range(1, 5)]
    public int Rating { get; set; }

    [StringLength(1000)]
    public string? Comment { get; set; }
}
