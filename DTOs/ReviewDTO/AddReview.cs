namespace E_CommerceApi.DTOs.ReviewDTO
{
    public class AddReview
    {
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string Comment { get; set; }
    }
}
