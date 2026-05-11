using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalahProject.DTOs;
using SalahProject.Interfaces;

namespace SalahProject.Controllers;

[ApiController]
[Route("api/restaurants")]
public class RestaurantController : ControllerBase
{
    private readonly IRestaurantService _restaurantService;

    public RestaurantController(IRestaurantService restaurantService)
    {
        _restaurantService = restaurantService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll()
    {
        var restaurants = await _restaurantService.GetAllRestaurantsAsync();
        return Ok(restaurants);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id)
    {
        var restaurant = await _restaurantService.GetRestaurantByIdAsync(id);
        if (restaurant == null)
            return NotFound();

        return Ok(restaurant);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateRestaurantDto createRestaurantDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var restaurant = await _restaurantService.CreateRestaurantAsync(createRestaurantDto);
        return CreatedAtAction(nameof(GetById), new { id = restaurant.Id }, restaurant);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Employee")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateRestaurantDto updateRestaurantDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var restaurant = await _restaurantService.UpdateRestaurantAsync(id, updateRestaurantDto);
        if (restaurant == null)
            return NotFound();

        return Ok(restaurant);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _restaurantService.DeleteRestaurantAsync(id);
        if (!success)
            return NotFound();

        return NoContent();
    }
}
