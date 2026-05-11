using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalahProject.Models;

public class OrderItem
{
    [Key]
    public int Id { get; set; }

    [ForeignKey("Order")]
    public int OrderId { get; set; }
    public Order? Order { get; set; }

    [ForeignKey("MenuItem")]
    public int MenuItemId { get; set; }
    public MenuItem? MenuItem { get; set; }

    [Range(1, 1000)]
    public int Quantity { get; set; }

    [Range(0.01, 10000)]
    public decimal UnitPrice { get; set; }

    [StringLength(300)]
    public string? SpecialInstructions { get; set; }

    // Navigation properties (none needed for OrderItem)
}
