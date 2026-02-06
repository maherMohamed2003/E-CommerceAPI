namespace E_CommerceApi.DTOs.Review
{
    public class ReviewDisplay
    {
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string Comment { get; set; }

        public string UserFullName { get; set; }

    }
}
