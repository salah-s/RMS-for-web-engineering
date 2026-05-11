using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using SalahProject.DTOs;
using SalahProject.Interfaces;

namespace SalahProject.Controllers;

[ApiController]
[Route("api/reviews")]
public class ReviewController : ControllerBase
{
    private readonly IReviewService _reviewService;

    public ReviewController(IReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    [HttpGet("restaurant/{restaurantId}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetRestaurantReviews(int restaurantId)
    {
        var reviews = await _reviewService.GetRestaurantReviewsAsync(restaurantId);
        return Ok(reviews);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] CreateReviewDto createReviewDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var review = await _reviewService.CreateReviewAsync(userId, createReviewDto);
        return CreatedAtAction(nameof(GetRestaurantReviews), new { restaurantId = review.Id }, review);
    }

    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> Update(int id, [FromBody] CreateReviewDto updateReviewDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var review = await _reviewService.UpdateReviewAsync(id, updateReviewDto);
        if (review == null)
            return NotFound();

        return Ok(review);
    }

    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _reviewService.DeleteReviewAsync(id);
        if (!success)
            return NotFound();

        return NoContent();
    }
}
