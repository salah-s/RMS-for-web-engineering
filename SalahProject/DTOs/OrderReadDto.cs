namespace SalahProject.DTOs;

public class OrderReadDto
{
    public int Id { get; set; }
    public string RestaurantName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public DateTime OrderDate { get; set; }
    public DateTime? DeliveredDate { get; set; }
    public string? DeliveryAddress { get; set; }
    public List<OrderItemReadDto> OrderItems { get; set; } = new();
}

public class OrderItemReadDto
{
    public int Id { get; set; }
    public string MenuItemName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Total => Quantity * UnitPrice;
    public string? SpecialInstructions { get; set; }
}
