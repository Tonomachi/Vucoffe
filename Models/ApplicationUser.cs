using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace VUCoffee.Models;

public class ApplicationUser : IdentityUser
{
    [StringLength(120)] public string FullName { get; set; } = "";
    [StringLength(300)] public string? Address { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
