using Microsoft.AspNetCore.Identity;

namespace PerfumeStore.Models.Entities;

// Extend IdentityUser to add custom fields beyond the default (Email, UserName...)
public class ApplicationUser : IdentityUser
{
    public string? FullName { get; set; }
    public string? Address { get; set; }

    // Navigation
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}