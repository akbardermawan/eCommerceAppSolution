

namespace eCommerceApp.Domain.Entities.Identity
{
    public class RefreshToken
    {
        public Guid Id { get; set; }
        public string? UserId { get; set; }
        public string? Token { get; set; }

        // Tambahan penting
        public DateTime ExpiryDate { get; set; }
        public bool IsRevoked { get; set; } = false;

        // Navigasi opsional ke AppUser
        public AppUser? User { get; set; }

    }
}
