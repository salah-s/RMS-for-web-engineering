namespace SalahProject.DTOs;

public class RestaurantReadDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Address { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public double Rating { get; set; }
    public int MenuItemCount { get; set; }
    public int EmployeeCount { get; set; }
}
