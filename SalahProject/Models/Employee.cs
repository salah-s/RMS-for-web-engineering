using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalahProject.Models;

public class Employee
{
    [Key]
    public int Id { get; set; }

    [ForeignKey("ApplicationUser")]
    [Required]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    [ForeignKey("Restaurant")]
    public int RestaurantId { get; set; }
    public Restaurant? Restaurant { get; set; }

    [Required]
    [StringLength(100)]
    public string Department { get; set; } = string.Empty; // Kitchen, Delivery, Customer Service

    [StringLength(300)]
    public string? Position { get; set; }

    [Range(0, 999999.99)]
    public decimal Salary { get; set; }

    public DateTime HireDate { get; set; } = DateTime.UtcNow;

    public bool IsActive { get; set; } = true;

    [Phone]
    public string? ContactNumber { get; set; }
}
