namespace NileWings.Models
{
    public class ApplicationUser
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public string? NationalId { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public string PasswordHash { get; set; } = null!;
        public string Role { get; set; } = "Customer";
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public LoyaltyAccount? Loyalty { get; set; }
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
