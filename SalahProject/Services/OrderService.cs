using Microsoft.EntityFrameworkCore;
using SalahProject.Database;
using SalahProject.DTOs;
using SalahProject.Interfaces;
using SalahProject.Models;

namespace SalahProject.Services;

public class OrderService : IOrderService
{
    private readonly ApplicationDbContext _context;

    public OrderService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<OrderReadDto>> GetAllOrdersAsync()
    {
        return await _context.Orders
            .Include(o => o.Restaurant)
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.MenuItem)
            .AsNoTracking()
            .Select(o => new OrderReadDto
            {
                Id = o.Id,
                RestaurantName = o.Restaurant!.Name,
                Status = o.Status,
                TotalAmount = o.TotalAmount,
                OrderDate = o.OrderDate,
                DeliveredDate = o.DeliveredDate,
                DeliveryAddress = o.DeliveryAddress,
                OrderItems = o.OrderItems.Select(oi => new OrderItemReadDto
                {
                    Id = oi.Id,
                    MenuItemName = oi.MenuItem!.Name,
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice,
                    SpecialInstructions = oi.SpecialInstructions
                }).ToList()
            })
            .ToListAsync();
    }

    public async Task<List<OrderReadDto>> GetUserOrdersAsync(string userId)
    {
        return await _context.Orders
            .Include(o => o.Restaurant)
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.MenuItem)
            .Where(o => o.UserId == userId)
            .AsNoTracking()
            .Select(o => new OrderReadDto
            {
                Id = o.Id,
                RestaurantName = o.Restaurant!.Name,
                Status = o.Status,
                TotalAmount = o.TotalAmount,
                OrderDate = o.OrderDate,
                DeliveredDate = o.DeliveredDate,
                DeliveryAddress = o.DeliveryAddress,
                OrderItems = o.OrderItems.Select(oi => new OrderItemReadDto
                {
                    Id = oi.Id,
                    MenuItemName = oi.MenuItem!.Name,
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice,
                    SpecialInstructions = oi.SpecialInstructions
                }).ToList()
            })
            .ToListAsync();
    }

    public async Task<List<OrderReadDto>> GetRestaurantOrdersAsync(int restaurantId)
    {
        return await _context.Orders
            .Include(o => o.Restaurant)
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.MenuItem)
            .Where(o => o.RestaurantId == restaurantId)
            .AsNoTracking()
            .Select(o => new OrderReadDto
            {
                Id = o.Id,
                RestaurantName = o.Restaurant!.Name,
                Status = o.Status,
                TotalAmount = o.TotalAmount,
                OrderDate = o.OrderDate,
                DeliveredDate = o.DeliveredDate,
                DeliveryAddress = o.DeliveryAddress,
                OrderItems = o.OrderItems.Select(oi => new OrderItemReadDto
                {
                    Id = oi.Id,
                    MenuItemName = oi.MenuItem!.Name,
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice,
                    SpecialInstructions = oi.SpecialInstructions
                }).ToList()
            })
            .ToListAsync();
    }

    public async Task<OrderReadDto?> GetOrderByIdAsync(int id)
    {
        return await _context.Orders
            .Include(o => o.Restaurant)
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.MenuItem)
            .AsNoTracking()
            .Where(o => o.Id == id)
            .Select(o => new OrderReadDto
            {
                Id = o.Id,
                RestaurantName = o.Restaurant!.Name,
                Status = o.Status,
                TotalAmount = o.TotalAmount,
                OrderDate = o.OrderDate,
                DeliveredDate = o.DeliveredDate,
                DeliveryAddress = o.DeliveryAddress,
                OrderItems = o.OrderItems.Select(oi => new OrderItemReadDto
                {
                    Id = oi.Id,
                    MenuItemName = oi.MenuItem!.Name,
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice,
                    SpecialInstructions = oi.SpecialInstructions
                }).ToList()
            })
            .FirstOrDefaultAsync();
    }

    public async Task<OrderReadDto> CreateOrderAsync(string userId, CreateOrderDto createOrderDto)
    {
        var totalAmount = 0m;
        var order = new Order
        {
            UserId = userId,
            RestaurantId = createOrderDto.RestaurantId,
            DeliveryAddress = createOrderDto.DeliveryAddress,
            SpecialNotes = createOrderDto.SpecialNotes,
            Status = "Pending",
            OrderDate = DateTime.UtcNow
        };

        foreach (var item in createOrderDto.OrderItems)
        {
            var menuItem = await _context.MenuItems.FindAsync(item.MenuItemId);
            if (menuItem != null)
            {
                var orderItem = new OrderItem
                {
                    MenuItemId = item.MenuItemId,
                    Quantity = item.Quantity,
                    UnitPrice = menuItem.Price,
                    SpecialInstructions = item.SpecialInstructions
                };
                order.OrderItems.Add(orderItem);
                totalAmount += menuItem.Price * item.Quantity;
            }
        }

        order.TotalAmount = totalAmount;
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        var restaurant = await _context.Restaurants.FindAsync(createOrderDto.RestaurantId);

        return new OrderReadDto
        {
            Id = order.Id,
            RestaurantName = restaurant?.Name ?? "Unknown",
            Status = order.Status,
            TotalAmount = order.TotalAmount,
            OrderDate = order.OrderDate,
            DeliveredDate = order.DeliveredDate,
            DeliveryAddress = order.DeliveryAddress,
            OrderItems = order.OrderItems.Select(oi => new OrderItemReadDto
            {
                Id = oi.Id,
                MenuItemName = oi.MenuItem?.Name ?? "Unknown",
                Quantity = oi.Quantity,
                UnitPrice = oi.UnitPrice,
                SpecialInstructions = oi.SpecialInstructions
            }).ToList()
        };
    }

    public async Task<bool> UpdateOrderStatusAsync(int orderId, string status)
    {
        var order = await _context.Orders.FindAsync(orderId);
        if (order == null) return false;

        order.Status = status;
        if (status == "Delivered")
            order.DeliveredDate = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> CancelOrderAsync(int orderId)
    {
        var order = await _context.Orders.FindAsync(orderId);
        if (order == null) return false;

        if (order.Status != "Pending" && order.Status != "Confirmed")
            return false; // Can only cancel pending or confirmed orders

        order.Status = "Cancelled";
        await _context.SaveChangesAsync();
        return true;
    }
}
