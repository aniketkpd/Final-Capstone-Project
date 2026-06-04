using System.ComponentModel.DataAnnotations;

namespace CustomerSupport.API.Models;

public class Customer
{
    public int CustomerId { get; set; }
    [Required, MaxLength(100)] public string Name { get; set; } = string.Empty;
    [Required, EmailAddress, MaxLength(150)] public string Email { get; set; } = string.Empty;
    [Required] public string PasswordHash { get; set; } = string.Empty;
    [Required, MaxLength(20)] public string Role { get; set; } = "Customer"; // Customer | Admin
    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
