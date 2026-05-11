using System.ComponentModel.DataAnnotations;

namespace SalahProject.Models;

public class Restaurant
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [Required]
    [StringLength(300)]
    public string Address { get; set; } = string.Empty;

    [Phone]
    public string? PhoneNumber { get; set; }

    [EmailAddress]
    public string? Email { get; set; }

    [Range(0, 5)]
    public double Rating { get; set; } = 0;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public List<MenuItem> MenuItems { get; set; } = new();
    public List<MenuCategory> Categories { get; set; } = new();
    public List<Order> Orders { get; set; } = new();
    public List<Employee> Employees { get; set; } = new();
    public List<Review> Reviews { get; set; } = new();
}
