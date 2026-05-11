using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalahProject.DTOs;
using SalahProject.Interfaces;

namespace SalahProject.Controllers;

[ApiController]
[Route("api/employees")]
[Authorize]
public class EmployeeController : ControllerBase
{
    private readonly IEmployeeService _employeeService;

    public EmployeeController(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAll()
    {
        var employees = await _employeeService.GetAllEmployeesAsync();
        return Ok(employees);
    }

    [HttpGet("restaurant/{restaurantId}")]
    [Authorize(Roles = "Admin,Employee")]
    public async Task<IActionResult> GetByRestaurant(int restaurantId)
    {
        var employees = await _employeeService.GetRestaurantEmployeesAsync(restaurantId);
        return Ok(employees);
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Admin,Employee")]
    public async Task<IActionResult> GetById(int id)
    {
        var employee = await _employeeService.GetEmployeeByIdAsync(id);
        if (employee == null)
            return NotFound();

        return Ok(employee);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateEmployeeDto createEmployeeDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var employee = await _employeeService.CreateEmployeeAsync(createEmployeeDto);
        return CreatedAtAction(nameof(GetById), new { id = employee.Id }, employee);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] CreateEmployeeDto updateEmployeeDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var employee = await _employeeService.UpdateEmployeeAsync(id, updateEmployeeDto);
        if (employee == null)
            return NotFound();

        return Ok(employee);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _employeeService.DeleteEmployeeAsync(id);
        if (!success)
            return NotFound();

        return NoContent();
    }
}
