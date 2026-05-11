using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalahProject.Models;

public class Order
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

    [StringLength(300)]
    public string? DeliveryAddress { get; set; }

    [Required]
    [StringLength(50)]
    public string Status { get; set; } = "Pending"; // Pending, Confirmed, Preparing, Ready, Delivered, Cancelled

    [Range(0, 999999.99)]
    public decimal TotalAmount { get; set; }

    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public DateTime? DeliveredDate { get; set; }

    [StringLength(500)]
    public string? SpecialNotes { get; set; }

    // Navigation properties
    public List<OrderItem> OrderItems { get; set; } = new();
}
