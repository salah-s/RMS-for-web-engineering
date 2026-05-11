using SalahProject.DTOs;

namespace SalahProject.Interfaces;

public interface IEmployeeService
{
    Task<List<EmployeeReadDto>> GetAllEmployeesAsync();
    Task<List<EmployeeReadDto>> GetRestaurantEmployeesAsync(int restaurantId);
    Task<EmployeeReadDto?> GetEmployeeByIdAsync(int id);
    Task<EmployeeReadDto> CreateEmployeeAsync(CreateEmployeeDto createEmployeeDto);
    Task<EmployeeReadDto?> UpdateEmployeeAsync(int id, CreateEmployeeDto updateEmployeeDto);
    Task<bool> DeleteEmployeeAsync(int id);
}
