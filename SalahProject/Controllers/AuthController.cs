using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using SalahProject.DTOs;
using SalahProject.Interfaces;

namespace SalahProject.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _authService.RegisterAsync(registerDto);
        var resultDict = (result as dynamic);
        if (resultDict?.success == true)
        {
            SetAuthCookie(resultDict.token);
        }
        return Ok(result);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _authService.LoginAsync(loginDto);
        if (result is not null && result.GetType().GetProperty("success")?.GetValue(result) as bool? == false)
            return Unauthorized(result);

        var resultDict = (result as dynamic);
        if (resultDict?.success == true)
        {
            SetAuthCookie(resultDict.token);
        }
        return Ok(result);
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> GetCurrentUser()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var result = await _authService.GetCurrentUserAsync(userId);
        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        await _authService.LogoutAsync(userId);
        return Ok(new { message = "Logout successful" });
    }

    [HttpDelete("me")]
    [Authorize]
    public async Task<IActionResult> DeleteCurrentUser()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var success = await _authService.DeleteUserAsync(userId);
        if (!success)
            return NotFound();

        return Ok(new { message = "Account deleted successfully" });
    }

    [HttpPut("me")]
    [Authorize]
    public async Task<IActionResult> UpdateCurrentUser([FromBody] UpdateProfileDto updateProfileDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var success = await _authService.UpdateProfileAsync(userId, updateProfileDto);
        if (!success)
            return NotFound();

        var user = await _authService.GetCurrentUserAsync(userId);
        return Ok(user);
    }

    [HttpPost("change-password")]
    [Authorize]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto changePasswordDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var success = await _authService.ChangePasswordAsync(userId, changePasswordDto);
        if (!success)
            return BadRequest(new { message = "Failed to change password" });

        return Ok(new { message = "Password changed successfully" });
    }

    [HttpGet("users")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllUsers()
    {
        var users = await _authService.GetAllUsersAsync();
        return Ok(users);
    }

    [HttpPut("users/{userId}/role")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateUserRole(string userId, [FromBody] RoleUpdateDto roleUpdateDto)
    {
        var success = await _authService.UpdateUserRoleAsync(userId, roleUpdateDto);
        if (!success)
            return BadRequest(new { message = "Failed to update role" });

        return Ok(new { message = "Role updated successfully" });
    }

    [HttpGet("role-requests")]
    [Authorize(Roles = "Admin,Employee")]
    public async Task<IActionResult> GetPendingRoleRequests()
    {
        var requests = await _authService.GetPendingRoleRequestsAsync();
        return Ok(requests);
    }

    [HttpPost("role-requests/{userId}/approve")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ApproveRoleRequest(string userId)
    {
        var success = await _authService.ApproveRoleRequestAsync(userId);
        if (!success)
            return BadRequest(new { message = "Failed to approve request" });

        return Ok(new { message = "Role request approved successfully" });
    }

    [HttpPost("role-requests/{userId}/deny")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DenyRoleRequest(string userId)
    {
        var success = await _authService.DenyRoleRequestAsync(userId);
        if (!success)
            return BadRequest(new { message = "Failed to deny request" });

        return Ok(new { message = "Role request denied" });
    }

    [HttpPost("me/request-role")]
    [Authorize]
    public async Task<IActionResult> RequestRole([FromBody] RoleUpdateDto roleUpdateDto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var success = await _authService.RequestRoleAsync(userId, roleUpdateDto.Role);
        if (!success)
            return BadRequest(new { message = "Failed to request role" });

        return Ok(new { message = $"Role request for '{roleUpdateDto.Role}' submitted successfully" });
    }

    private void SetAuthCookie(string token)
    {
        Response.Cookies.Append("jwt", token, new CookieOptions
        {
            HttpOnly = true,
            Secure = false, // false for development, true for HTTPS production
            SameSite = SameSiteMode.Lax,
            Path = "/",
            Expires = DateTimeOffset.UtcNow.AddDays(7)
        });
    }
}
