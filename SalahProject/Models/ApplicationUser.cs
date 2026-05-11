
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace SalahProject.Models;

public class ApplicationUser : IdentityUser
{
	[Required]
	[StringLength(100)]
	public string FirstName { get; set; } = string.Empty;

	[Required]
	[StringLength(100)]
	public string LastName { get; set; } = string.Empty;

	public string? RequestedRole { get; set; } // Role requested during registration (pending admin approval)

	[StringLength(500)]
	public string? Address { get; set; }

	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

	// Navigation properties
	public List<Order> Orders { get; set; } = new();
	public List<Review> Reviews { get; set; } = new();
	public Employee? Employee { get; set; }
}


