using Microsoft.EntityFrameworkCore;
using SalahProject.Database;
using SalahProject.DTOs;
using SalahProject.Interfaces;
using SalahProject.Models;

namespace SalahProject.Services;

public class EmployeeService : IEmployeeService
{
    private readonly ApplicationDbContext _context;

    public EmployeeService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<EmployeeReadDto>> GetAllEmployeesAsync()
    {
        return await _context.Employees
            .Include(e => e.User)
            .AsNoTracking()
            .Select(e => new EmployeeReadDto
            {
                Id = e.Id,
                UserName = e.User!.FirstName + " " + e.User.LastName,
                UserEmail = e.User.Email ?? "N/A",
                Department = e.Department,
                Position = e.Position,
                Salary = e.Salary,
                HireDate = e.HireDate,
                IsActive = e.IsActive,
                ContactNumber = e.ContactNumber
            })
            .ToListAsync();
    }

    public async Task<List<EmployeeReadDto>> GetRestaurantEmployeesAsync(int restaurantId)
    {
        return await _context.Employees
            .Include(e => e.User)
            .Where(e => e.RestaurantId == restaurantId)
            .AsNoTracking()
            .Select(e => new EmployeeReadDto
            {
                Id = e.Id,
                UserName = e.User!.FirstName + " " + e.User.LastName,
                UserEmail = e.User.Email ?? "N/A",
                Department = e.Department,
                Position = e.Position,
                Salary = e.Salary,
                HireDate = e.HireDate,
                IsActive = e.IsActive,
                ContactNumber = e.ContactNumber
            })
            .ToListAsync();
    }

    public async Task<EmployeeReadDto?> GetEmployeeByIdAsync(int id)
    {
        return await _context.Employees
            .Include(e => e.User)
            .AsNoTracking()
            .Where(e => e.Id == id)
            .Select(e => new EmployeeReadDto
            {
                Id = e.Id,
                UserName = e.User!.FirstName + " " + e.User.LastName,
                UserEmail = e.User.Email ?? "N/A",
                Department = e.Department,
                Position = e.Position,
                Salary = e.Salary,
                HireDate = e.HireDate,
                IsActive = e.IsActive,
                ContactNumber = e.ContactNumber
            })
            .FirstOrDefaultAsync();
    }

    public async Task<EmployeeReadDto> CreateEmployeeAsync(CreateEmployeeDto createEmployeeDto)
    {
        var employee = new Employee
        {
            UserId = createEmployeeDto.UserId,
            RestaurantId = createEmployeeDto.RestaurantId,
            Department = createEmployeeDto.Department,
            Position = createEmployeeDto.Position,
            Salary = createEmployeeDto.Salary,
            ContactNumber = createEmployeeDto.ContactNumber,
            HireDate = DateTime.UtcNow
        };

        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();

        var user = await _context.Users.FindAsync(createEmployeeDto.UserId);

        return new EmployeeReadDto
        {
            Id = employee.Id,
            UserName = $"{user?.FirstName} {user?.LastName}",
            UserEmail = user?.Email ?? "N/A",
            Department = employee.Department,
            Position = employee.Position,
            Salary = employee.Salary,
            HireDate = employee.HireDate,
            IsActive = employee.IsActive,
            ContactNumber = employee.ContactNumber
        };
    }

    public async Task<EmployeeReadDto?> UpdateEmployeeAsync(int id, CreateEmployeeDto updateEmployeeDto)
    {
        var employee = await _context.Employees.FindAsync(id);
        if (employee == null) return null;

        employee.UserId = updateEmployeeDto.UserId;
        employee.RestaurantId = updateEmployeeDto.RestaurantId;
        employee.Department = updateEmployeeDto.Department;
        employee.Position = updateEmployeeDto.Position;
        employee.Salary = updateEmployeeDto.Salary;
        employee.ContactNumber = updateEmployeeDto.ContactNumber;

        await _context.SaveChangesAsync();

        var user = await _context.Users.FindAsync(updateEmployeeDto.UserId);

        return new EmployeeReadDto
        {
            Id = employee.Id,
            UserName = $"{user?.FirstName} {user?.LastName}",
            UserEmail = user?.Email ?? "N/A",
            Department = employee.Department,
            Position = employee.Position,
            Salary = employee.Salary,
            HireDate = employee.HireDate,
            IsActive = employee.IsActive,
            ContactNumber = employee.ContactNumber
        };
    }

    public async Task<bool> DeleteEmployeeAsync(int id)
    {
        var employee = await _context.Employees.FindAsync(id);
        if (employee == null) return false;

        _context.Employees.Remove(employee);
        await _context.SaveChangesAsync();
        return true;
    }
}
