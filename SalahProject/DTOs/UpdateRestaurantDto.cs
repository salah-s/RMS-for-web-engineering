using System.ComponentModel.DataAnnotations;

namespace SalahProject.DTOs;

public class UpdateRestaurantDto
{
    [StringLength(150, MinimumLength = 3)]
    public string? Name { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }

    [StringLength(300)]
    public string? Address { get; set; }

    [Phone]
    public string? PhoneNumber { get; set; }

    [EmailAddress]
    public string? Email { get; set; }
}
