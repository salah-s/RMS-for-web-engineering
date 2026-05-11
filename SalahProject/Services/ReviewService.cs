using Microsoft.EntityFrameworkCore;
using SalahProject.Database;
using SalahProject.DTOs;
using SalahProject.Interfaces;
using SalahProject.Models;

namespace SalahProject.Services;

public class ReviewService : IReviewService
{
    private readonly ApplicationDbContext _context;

    public ReviewService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<ReviewReadDto>> GetRestaurantReviewsAsync(int restaurantId)
    {
        return await _context.Reviews
            .Include(r => r.User)
            .Where(r => r.RestaurantId == restaurantId)
            .AsNoTracking()
            .Select(r => new ReviewReadDto
            {
                Id = r.Id,
                UserName = r.User!.FirstName + " " + r.User.LastName,
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedAt = r.CreatedAt
            })
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<ReviewReadDto> CreateReviewAsync(string userId, CreateReviewDto createReviewDto)
    {
        var review = new Review
        {
            RestaurantId = createReviewDto.RestaurantId,
            UserId = userId,
            OrderId = createReviewDto.OrderId,
            Rating = createReviewDto.Rating,
            Comment = createReviewDto.Comment,
            CreatedAt = DateTime.UtcNow
        };

        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();

        // Update restaurant rating
        var allReviews = await _context.Reviews
            .Where(r => r.RestaurantId == createReviewDto.RestaurantId)
            .ToListAsync();

        var restaurant = await _context.Restaurants.FindAsync(createReviewDto.RestaurantId);
        if (restaurant != null)
        {
            restaurant.Rating = allReviews.Count > 0 ? allReviews.Average(r => r.Rating) : 0;
            await _context.SaveChangesAsync();
        }

        var user = await _context.Users.FindAsync(userId);

        return new ReviewReadDto
        {
            Id = review.Id,
            UserName = $"{user?.FirstName} {user?.LastName}",
            Rating = review.Rating,
            Comment = review.Comment,
            CreatedAt = review.CreatedAt
        };
    }

    public async Task<ReviewReadDto?> UpdateReviewAsync(int reviewId, CreateReviewDto updateReviewDto)
    {
        var review = await _context.Reviews.FindAsync(reviewId);
        if (review == null) return null;

        review.RestaurantId = updateReviewDto.RestaurantId;
        review.OrderId = updateReviewDto.OrderId;
        review.Rating = updateReviewDto.Rating;
        review.Comment = updateReviewDto.Comment;

        await _context.SaveChangesAsync();

        var user = await _context.Users.FindAsync(review.UserId);
        return new ReviewReadDto
        {
            Id = review.Id,
            UserName = $"{user?.FirstName} {user?.LastName}",
            Rating = review.Rating,
            Comment = review.Comment,
            CreatedAt = review.CreatedAt
        };
    }

    public async Task<bool> DeleteReviewAsync(int reviewId)
    {
        var review = await _context.Reviews.FindAsync(reviewId);
        if (review == null) return false;

        var restaurantId = review.RestaurantId;
        _context.Reviews.Remove(review);
        await _context.SaveChangesAsync();

        // Update restaurant rating
        var allReviews = await _context.Reviews
            .Where(r => r.RestaurantId == restaurantId)
            .ToListAsync();

        var restaurant = await _context.Restaurants.FindAsync(restaurantId);
        if (restaurant != null)
        {
            restaurant.Rating = allReviews.Count > 0 ? allReviews.Average(r => r.Rating) : 0;
            await _context.SaveChangesAsync();
        }

        return true;
    }
}
