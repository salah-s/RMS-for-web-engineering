using System.ComponentModel.DataAnnotations;

namespace SalahProject.DTOs;

public class UpdateOrderStatusDto
{
    [Required]
    public int OrderId { get; set; }

    [Required]
    [StringLength(50)]
    public string Status { get; set; } = string.Empty;
}
