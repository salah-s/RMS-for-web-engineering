using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace SalahProject.DTOs;

public class RegisterDto
{
    [Required]
    [EmailAddress]
    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(32, MinimumLength = 6)]
    [JsonPropertyName("password")]
    public string Password { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 2)]
    [JsonPropertyName("firstName")]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 2)]
    [JsonPropertyName("lastName")]
    public string LastName { get; set; } = string.Empty;

    [Phone]
    [JsonPropertyName("phoneNumber")]
    public string? PhoneNumber { get; set; }

    [StringLength(500)]
    [JsonPropertyName("address")]
    public string? Address { get; set; }

    [JsonPropertyName("role")]
    public string? Role { get; set; } // Requested role (User, Employee, or Admin)
}
