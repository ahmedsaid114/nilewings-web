namespace NileWings.Domain.Entities;

/// <summary>
/// A NileWings account. This is a plain object: the store owns it, there is no identity
/// framework behind it. Passwords are kept as a hash produced by the password hasher.
/// </summary>
public class ApplicationUser
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Email { get; set; } = default!;
    public string PasswordHash { get; set; } = default!;
    public string? PhoneNumber { get; set; }
    public string FullName { get; set; } = default!;
    public bool EmailConfirmed { get; set; } = true;
    public List<string> Roles { get; set; } = [];
    public DateOnly? DateOfBirth { get; set; }
    public string? NationalId { get; set; }
    public string PreferredLanguage { get; set; } = "ar";
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public LoyaltyAccount? Loyalty { get; set; }
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
