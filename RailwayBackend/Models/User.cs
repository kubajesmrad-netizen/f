namespace SMGBackend.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public bool IsAdmin { get; set; }
        public bool IsCeo { get; set; }
        public string Role { get; set; } = "user"; // user, admin, ceo
        public DateTime CreatedAt { get; set; }
        public DateTime LastLogin { get; set; }
        public decimal WalletBalance { get; set; }

        public string DisplayRole => IsCeo ? "CEO" : IsAdmin ? "ADMIN" : "USER";
    }
}
