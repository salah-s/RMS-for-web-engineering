using SalahProject.DTOs;

namespace SalahProject.Interfaces;

public interface IMenuCategoryService
{
    Task<List<MenuCategoryReadDto>> GetAllCategoriesAsync();
    Task<List<MenuCategoryReadDto>> GetRestaurantCategoriesAsync(int restaurantId);
    Task<MenuCategoryReadDto?> GetCategoryByIdAsync(int id);
    Task<MenuCategoryReadDto> CreateCategoryAsync(CreateMenuCategoryDto createCategoryDto);
    Task<MenuCategoryReadDto?> UpdateCategoryAsync(int id, CreateMenuCategoryDto updateCategoryDto);
    Task<bool> DeleteCategoryAsync(int id);
}
