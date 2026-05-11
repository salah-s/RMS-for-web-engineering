using SalahProject.DTOs;

namespace SalahProject.Interfaces;

public interface IOrderService
{
    Task<List<OrderReadDto>> GetAllOrdersAsync();
    Task<List<OrderReadDto>> GetUserOrdersAsync(string userId);
    Task<List<OrderReadDto>> GetRestaurantOrdersAsync(int restaurantId);
    Task<OrderReadDto?> GetOrderByIdAsync(int id);
    Task<OrderReadDto> CreateOrderAsync(string userId, CreateOrderDto createOrderDto);
    Task<bool> UpdateOrderStatusAsync(int orderId, string status);
    Task<bool> CancelOrderAsync(int orderId);
}
