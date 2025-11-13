using Microsoft.AspNetCore.Identity;

namespace CompanyPortal.Domain.Entities;

public class ApplicationUser : IdentityUser
{
    public ApplicationUser()
    {
        Id = Ulid.NewUlid().ToString();
    }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    
    public required string Role { get; set; }
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public string? RefreshToken { get; set; }
    public DateTime RefreshTokenExpiryTime { get; set; }
  
    // Navigation properties for different user types
    public Employee? Employee { get; set; }
}