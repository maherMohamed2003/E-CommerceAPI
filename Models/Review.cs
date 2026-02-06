namespace E_CommerceApi.Models
{
    public class Review
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int UserId { get; set; }
        public DateTime CreatedAt { get; set; }  = DateTime.Now;
        public string Comment { get; set; }

        public User User { get; set; }
        public Product Product { get; set; }
    }
}
