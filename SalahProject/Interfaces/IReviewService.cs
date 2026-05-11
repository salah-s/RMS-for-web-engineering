using SalahProject.DTOs;

namespace SalahProject.Interfaces;

public interface IReviewService
{
    Task<List<ReviewReadDto>> GetRestaurantReviewsAsync(int restaurantId);
    Task<ReviewReadDto> CreateReviewAsync(string userId, CreateReviewDto createReviewDto);
    Task<ReviewReadDto?> UpdateReviewAsync(int reviewId, CreateReviewDto updateReviewDto);
    Task<bool> DeleteReviewAsync(int reviewId);
}
