namespace E_CommerceApi.Models
{
    public class User
    {
        public int Id { get; set; }

        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Address { get; set; }
        public byte[] ProfileImage { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime LastUpdatedAt { get; set; } = DateTime.Now;
        public DateOnly DateOfBirth { get; set; }
        public List<Product> Products { get; set; } = null;
        public List<Role> Roles { get; set; }
        public Cart Cart { get; set; } = new Cart();
        public List<RefreshToken> RefreshTokens { get; set; }
    }
}
