using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalahProject.DTOs;
using SalahProject.Interfaces;

namespace SalahProject.Controllers;

[ApiController]
[Route("api/menu-items")]
public class MenuItemController : ControllerBase
{
    private readonly IMenuItemService _menuItemService;

    public MenuItemController(IMenuItemService menuItemService)
    {
        _menuItemService = menuItemService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll()
    {
        var items = await _menuItemService.GetAllMenuItemsAsync();
        return Ok(items);
    }

    [HttpGet("restaurant/{restaurantId}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetByRestaurant(int restaurantId)
    {
        var items = await _menuItemService.GetMenuItemsByRestaurantAsync(restaurantId);
        return Ok(items);
    }

    [HttpGet("category/{categoryId}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetByCategory(int categoryId)
    {
        var items = await _menuItemService.GetMenuItemsByCategoryAsync(categoryId);
        return Ok(items);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _menuItemService.GetMenuItemByIdAsync(id);
        if (item == null)
            return NotFound();

        return Ok(item);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Employee")]
    public async Task<IActionResult> Create([FromBody] CreateMenuItemDto createMenuItemDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var item = await _menuItemService.CreateMenuItemAsync(createMenuItemDto);
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Employee")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateMenuItemDto updateMenuItemDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var item = await _menuItemService.UpdateMenuItemAsync(id, updateMenuItemDto);
        if (item == null)
            return NotFound();

        return Ok(item);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _menuItemService.DeleteMenuItemAsync(id);
        if (!success)
            return NotFound();

        return NoContent();
    }
}
