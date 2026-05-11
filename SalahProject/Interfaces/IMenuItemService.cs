using SalahProject.DTOs;

namespace SalahProject.Interfaces;

public interface IMenuItemService
{
    Task<List<MenuItemReadDto>> GetAllMenuItemsAsync();
    Task<List<MenuItemReadDto>> GetMenuItemsByRestaurantAsync(int restaurantId);
    Task<List<MenuItemReadDto>> GetMenuItemsByCategoryAsync(int categoryId);
    Task<MenuItemReadDto?> GetMenuItemByIdAsync(int id);
    Task<MenuItemReadDto> CreateMenuItemAsync(CreateMenuItemDto createMenuItemDto);
    Task<MenuItemReadDto?> UpdateMenuItemAsync(int id, UpdateMenuItemDto updateMenuItemDto);
    Task<bool> DeleteMenuItemAsync(int id);
}
