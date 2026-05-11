using Microsoft.EntityFrameworkCore;
using SalahProject.Database;
using SalahProject.DTOs;
using SalahProject.Interfaces;
using SalahProject.Models;

namespace SalahProject.Services;

public class MenuCategoryService : IMenuCategoryService
{
    private readonly ApplicationDbContext _context;

    public MenuCategoryService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<MenuCategoryReadDto>> GetAllCategoriesAsync()
    {
        return await _context.MenuCategories
            .AsNoTracking()
            .Select(c => new MenuCategoryReadDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                RestaurantId = c.RestaurantId,
                MenuItemCount = c.MenuItems.Count
            })
            .ToListAsync();
    }

    public async Task<List<MenuCategoryReadDto>> GetRestaurantCategoriesAsync(int restaurantId)
    {
        return await _context.MenuCategories
            .Where(c => c.RestaurantId == restaurantId)
            .AsNoTracking()
            .Select(c => new MenuCategoryReadDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                RestaurantId = c.RestaurantId,
                MenuItemCount = c.MenuItems.Count
            })
            .ToListAsync();
    }

    public async Task<MenuCategoryReadDto?> GetCategoryByIdAsync(int id)
    {
        return await _context.MenuCategories
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new MenuCategoryReadDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                RestaurantId = c.RestaurantId,
                MenuItemCount = c.MenuItems.Count
            })
            .FirstOrDefaultAsync();
    }

    public async Task<MenuCategoryReadDto> CreateCategoryAsync(CreateMenuCategoryDto createCategoryDto)
    {
        var category = new MenuCategory
        {
            Name = createCategoryDto.Name,
            Description = createCategoryDto.Description,
            RestaurantId = createCategoryDto.RestaurantId,
            CreatedAt = DateTime.UtcNow
        };

        _context.MenuCategories.Add(category);
        await _context.SaveChangesAsync();

        return new MenuCategoryReadDto
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            RestaurantId = category.RestaurantId,
            MenuItemCount = 0
        };
    }

    public async Task<MenuCategoryReadDto?> UpdateCategoryAsync(int id, CreateMenuCategoryDto updateCategoryDto)
    {
        var category = await _context.MenuCategories.FindAsync(id);
        if (category == null) return null;

        category.Name = updateCategoryDto.Name;
        category.Description = updateCategoryDto.Description;
        category.RestaurantId = updateCategoryDto.RestaurantId;

        await _context.SaveChangesAsync();

        return new MenuCategoryReadDto
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            RestaurantId = category.RestaurantId,
            MenuItemCount = category.MenuItems.Count
        };
    }

    public async Task<bool> DeleteCategoryAsync(int id)
    {
        var category = await _context.MenuCategories.FindAsync(id);
        if (category == null) return false;

        _context.MenuCategories.Remove(category);
        await _context.SaveChangesAsync();
        return true;
    }
}
