using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace SalahProject.DTOs;

public class UpdateProfileDto
{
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
}
