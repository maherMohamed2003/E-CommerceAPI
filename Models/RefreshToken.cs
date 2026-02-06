using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;

namespace E_CommerceApi.Models
{
    [Owned]
    public class RefreshToken
    {
        public string Token { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public bool IsExpire => DateTime.Now > ExpiresAt;
        public DateTime? RevokedAt { get; set; }
        public bool IsActive => RevokedAt == null && !IsExpire;
        public static RefreshToken GenerateRefreshToken()
        {
            var randomToken = new byte[32];
            var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomToken);
            return new RefreshToken
            {
                Token = Convert.ToBase64String(randomToken),
                CreatedAt = DateTime.Now,
                ExpiresAt = DateTime.Now.AddSeconds(40)
            };
        }

    }
}
