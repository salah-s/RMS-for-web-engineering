using SalahProject.DTOs;

namespace SalahProject.Interfaces;
using SalahProject.Models;


public interface IAuthService
{
    Task<object?> RegisterAsync(RegisterDto registerDto);
    Task<object?> LoginAsync(LoginDto loginDto);
    Task<object?> GetCurrentUserAsync(string userId);
    Task<bool> LogoutAsync(string userId);
    Task<bool> DeleteUserAsync(string userId);
    Task<bool> UpdateProfileAsync(string userId, UpdateProfileDto updateProfileDto);
    Task<bool> ChangePasswordAsync(string userId, ChangePasswordDto changePasswordDto);
    Task<List<object>> GetAllUsersAsync();
    Task<bool> UpdateUserRoleAsync(string userId, RoleUpdateDto roleUpdateDto);
    Task<List<object>> GetPendingRoleRequestsAsync();
    Task<bool> ApproveRoleRequestAsync(string userId);
    Task<bool> DenyRoleRequestAsync(string userId);
    Task<bool> RequestRoleAsync(string userId, string requestedRole);
    string GenerateJwtToken(ApplicationUser user, IList<string> roles);
}
