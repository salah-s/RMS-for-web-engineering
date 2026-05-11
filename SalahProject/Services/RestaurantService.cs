using Microsoft.EntityFrameworkCore;
using SalahProject.Database;
using SalahProject.DTOs;
using SalahProject.Interfaces;
using SalahProject.Models;

namespace SalahProject.Services;

public class RestaurantService : IRestaurantService
{
    private readonly ApplicationDbContext _context;

    public RestaurantService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<RestaurantReadDto>> GetAllRestaurantsAsync()
    {
        return await _context.Restaurants
            .AsNoTracking()
            .Select(r => new RestaurantReadDto
            {
                Id = r.Id,
                Name = r.Name,
                Description = r.Description,
                Address = r.Address,
                PhoneNumber = r.PhoneNumber,
                Email = r.Email,
                Rating = r.Rating,
                MenuItemCount = r.MenuItems.Count,
                EmployeeCount = r.Employees.Count
            })
            .ToListAsync();
    }

    public async Task<RestaurantReadDto?> GetRestaurantByIdAsync(int id)
    {
        return await _context.Restaurants
            .AsNoTracking()
            .Where(r => r.Id == id)
            .Select(r => new RestaurantReadDto
            {
                Id = r.Id,
                Name = r.Name,
                Description = r.Description,
                Address = r.Address,
                PhoneNumber = r.PhoneNumber,
                Email = r.Email,
                Rating = r.Rating,
                MenuItemCount = r.MenuItems.Count,
                EmployeeCount = r.Employees.Count
            })
            .FirstOrDefaultAsync();
    }

    public async Task<RestaurantReadDto> CreateRestaurantAsync(CreateRestaurantDto createRestaurantDto)
    {
        var restaurant = new Restaurant
        {
            Name = createRestaurantDto.Name,
            Description = createRestaurantDto.Description,
            Address = createRestaurantDto.Address,
            PhoneNumber = createRestaurantDto.PhoneNumber,
            Email = createRestaurantDto.Email,
            CreatedAt = DateTime.UtcNow
        };

        _context.Restaurants.Add(restaurant);
        await _context.SaveChangesAsync();

        return new RestaurantReadDto
        {
            Id = restaurant.Id,
            Name = restaurant.Name,
            Description = restaurant.Description,
            Address = restaurant.Address,
            PhoneNumber = restaurant.PhoneNumber,
            Email = restaurant.Email,
            Rating = restaurant.Rating,
            MenuItemCount = 0,
            EmployeeCount = 0
        };
    }

    public async Task<RestaurantReadDto?> UpdateRestaurantAsync(int id, UpdateRestaurantDto updateRestaurantDto)
    {
        var restaurant = await _context.Restaurants.FindAsync(id);
        if (restaurant == null) return null;

        if (!string.IsNullOrEmpty(updateRestaurantDto.Name))
            restaurant.Name = updateRestaurantDto.Name;
        if (!string.IsNullOrEmpty(updateRestaurantDto.Description))
            restaurant.Description = updateRestaurantDto.Description;
        if (!string.IsNullOrEmpty(updateRestaurantDto.Address))
            restaurant.Address = updateRestaurantDto.Address;
        if (!string.IsNullOrEmpty(updateRestaurantDto.PhoneNumber))
            restaurant.PhoneNumber = updateRestaurantDto.PhoneNumber;
        if (!string.IsNullOrEmpty(updateRestaurantDto.Email))
            restaurant.Email = updateRestaurantDto.Email;

        restaurant.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return new RestaurantReadDto
        {
            Id = restaurant.Id,
            Name = restaurant.Name,
            Description = restaurant.Description,
            Address = restaurant.Address,
            PhoneNumber = restaurant.PhoneNumber,
            Email = restaurant.Email,
            Rating = restaurant.Rating,
            MenuItemCount = restaurant.MenuItems.Count,
            EmployeeCount = restaurant.Employees.Count
        };
    }

    public async Task<bool> DeleteRestaurantAsync(int id)
    {
        var restaurant = await _context.Restaurants.FindAsync(id);
        if (restaurant == null) return false;

        _context.Restaurants.Remove(restaurant);
        await _context.SaveChangesAsync();
        return true;
    }
}
