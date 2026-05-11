using Microsoft.EntityFrameworkCore;
using SalahProject.Database;
using SalahProject.DTOs;
using SalahProject.Interfaces;
using SalahProject.Models;

namespace SalahProject.Services;

public class MenuItemService : IMenuItemService
{
    private readonly ApplicationDbContext _context;

    public MenuItemService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<MenuItemReadDto>> GetAllMenuItemsAsync()
    {
        return await _context.MenuItems
            .Include(m => m.Category)
            .Include(m => m.Restaurant)
            .AsNoTracking()
            .Select(m => new MenuItemReadDto
            {
                Id = m.Id,
                Name = m.Name,
                Description = m.Description,
                Price = m.Price,
                IsAvailable = m.IsAvailable,
                ImageUrl = m.ImageUrl,
                CategoryName = m.Category!.Name,
                RestaurantName = m.Restaurant!.Name
            })
            .ToListAsync();
    }

    public async Task<List<MenuItemReadDto>> GetMenuItemsByRestaurantAsync(int restaurantId)
    {
        return await _context.MenuItems
            .Include(m => m.Category)
            .Include(m => m.Restaurant)
            .Where(m => m.RestaurantId == restaurantId)
            .AsNoTracking()
            .Select(m => new MenuItemReadDto
            {
                Id = m.Id,
                Name = m.Name,
                Description = m.Description,
                Price = m.Price,
                IsAvailable = m.IsAvailable,
                ImageUrl = m.ImageUrl,
                CategoryName = m.Category!.Name,
                RestaurantName = m.Restaurant!.Name
            })
            .ToListAsync();
    }

    public async Task<List<MenuItemReadDto>> GetMenuItemsByCategoryAsync(int categoryId)
    {
        return await _context.MenuItems
            .Include(m => m.Category)
            .Include(m => m.Restaurant)
            .Where(m => m.CategoryId == categoryId)
            .AsNoTracking()
            .Select(m => new MenuItemReadDto
            {
                Id = m.Id,
                Name = m.Name,
                Description = m.Description,
                Price = m.Price,
                IsAvailable = m.IsAvailable,
                ImageUrl = m.ImageUrl,
                CategoryName = m.Category!.Name,
                RestaurantName = m.Restaurant!.Name
            })
            .ToListAsync();
    }

    public async Task<MenuItemReadDto?> GetMenuItemByIdAsync(int id)
    {
        return await _context.MenuItems
            .Include(m => m.Category)
            .Include(m => m.Restaurant)
            .AsNoTracking()
            .Where(m => m.Id == id)
            .Select(m => new MenuItemReadDto
            {
                Id = m.Id,
                Name = m.Name,
                Description = m.Description,
                Price = m.Price,
                IsAvailable = m.IsAvailable,
                ImageUrl = m.ImageUrl,
                CategoryName = m.Category!.Name,
                RestaurantName = m.Restaurant!.Name
            })
            .FirstOrDefaultAsync();
    }

    public async Task<MenuItemReadDto> CreateMenuItemAsync(CreateMenuItemDto createMenuItemDto)
    {
        var menuItem = new MenuItem
        {
            Name = createMenuItemDto.Name,
            Description = createMenuItemDto.Description,
            Price = createMenuItemDto.Price,
            IsAvailable = createMenuItemDto.IsAvailable,
            ImageUrl = createMenuItemDto.ImageUrl,
            RestaurantId = createMenuItemDto.RestaurantId,
            CategoryId = createMenuItemDto.CategoryId,
            CreatedAt = DateTime.UtcNow
        };

        _context.MenuItems.Add(menuItem);
        await _context.SaveChangesAsync();

        var category = await _context.MenuCategories.FindAsync(createMenuItemDto.CategoryId);
        var restaurant = await _context.Restaurants.FindAsync(createMenuItemDto.RestaurantId);

        return new MenuItemReadDto
        {
            Id = menuItem.Id,
            Name = menuItem.Name,
            Description = menuItem.Description,
            Price = menuItem.Price,
            IsAvailable = menuItem.IsAvailable,
            ImageUrl = menuItem.ImageUrl,
            CategoryName = category?.Name ?? "Unknown",
            RestaurantName = restaurant?.Name ?? "Unknown"
        };
    }

    public async Task<MenuItemReadDto?> UpdateMenuItemAsync(int id, UpdateMenuItemDto updateMenuItemDto)
    {
        var menuItem = await _context.MenuItems
            .Include(m => m.Category)
            .Include(m => m.Restaurant)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (menuItem == null) return null;

        if (!string.IsNullOrEmpty(updateMenuItemDto.Name))
            menuItem.Name = updateMenuItemDto.Name;
        if (!string.IsNullOrEmpty(updateMenuItemDto.Description))
            menuItem.Description = updateMenuItemDto.Description;
        if (updateMenuItemDto.Price.HasValue)
            menuItem.Price = updateMenuItemDto.Price.Value;
        if (updateMenuItemDto.IsAvailable.HasValue)
            menuItem.IsAvailable = updateMenuItemDto.IsAvailable.Value;
        if (!string.IsNullOrEmpty(updateMenuItemDto.ImageUrl))
            menuItem.ImageUrl = updateMenuItemDto.ImageUrl;
        if (updateMenuItemDto.CategoryId.HasValue)
            menuItem.CategoryId = updateMenuItemDto.CategoryId.Value;

        menuItem.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return new MenuItemReadDto
        {
            Id = menuItem.Id,
            Name = menuItem.Name,
            Description = menuItem.Description,
            Price = menuItem.Price,
            IsAvailable = menuItem.IsAvailable,
            ImageUrl = menuItem.ImageUrl,
            CategoryName = menuItem.Category!.Name,
            RestaurantName = menuItem.Restaurant!.Name
        };
    }

    public async Task<bool> DeleteMenuItemAsync(int id)
    {
        var menuItem = await _context.MenuItems.FindAsync(id);
        if (menuItem == null) return false;

        _context.MenuItems.Remove(menuItem);
        await _context.SaveChangesAsync();
        return true;
    }
}
