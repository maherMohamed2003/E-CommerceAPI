namespace E_CommerceApi.Models
{
    public class Cart
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public List<CartItem> CartItems { get; set; } = null;
    }
}
