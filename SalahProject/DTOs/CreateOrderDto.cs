using System.ComponentModel.DataAnnotations;

namespace SalahProject.DTOs;

public class CreateOrderDto
{
    [Required]
    public int RestaurantId { get; set; }

    [StringLength(300)]
    public string? DeliveryAddress { get; set; }

    [StringLength(500)]
    public string? SpecialNotes { get; set; }

    [Required]
    public List<OrderItemDto> OrderItems { get; set; } = new();
}

public class OrderItemDto
{
    [Required]
    public int MenuItemId { get; set; }

    [Required]
    [Range(1, 1000)]
    public int Quantity { get; set; }

    [StringLength(300)]
    public string? SpecialInstructions { get; set; }
}
