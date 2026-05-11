using SalahProject.DTOs;

namespace SalahProject.Interfaces;

public interface IRestaurantService
{
    Task<List<RestaurantReadDto>> GetAllRestaurantsAsync();
    Task<RestaurantReadDto?> GetRestaurantByIdAsync(int id);
    Task<RestaurantReadDto> CreateRestaurantAsync(CreateRestaurantDto createRestaurantDto);
    Task<RestaurantReadDto?> UpdateRestaurantAsync(int id, UpdateRestaurantDto updateRestaurantDto);
    Task<bool> DeleteRestaurantAsync(int id);
}
