using System.ComponentModel.DataAnnotations;

namespace SalahProject.DTOs;

public class RoleUpdateDto
{
    [Required]
    public string Role { get; set; } = string.Empty;
}
