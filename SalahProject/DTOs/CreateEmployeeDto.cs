using System.ComponentModel.DataAnnotations;

namespace SalahProject.DTOs;

public class CreateEmployeeDto
{
    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required]
    public int RestaurantId { get; set; }

    [Required]
    [StringLength(100)]
    public string Department { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Position { get; set; }

    [Required]
    [Range(0, 999999.99)]
    public decimal Salary { get; set; }

    [Phone]
    public string? ContactNumber { get; set; }
}
