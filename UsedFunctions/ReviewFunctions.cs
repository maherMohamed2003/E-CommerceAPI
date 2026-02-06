using E_CommerceApi.DTOs.Review;
using E_CommerceApi.Models;

namespace E_CommerceApi.UsedFunctions
{
    public static class ReviewFunctions
    {
        public static ReviewDisplay MapReviewInfo(Review r)
        {
            return new ReviewDisplay
            {
                CreatedAt = r.CreatedAt,
                Comment = r.Comment,
                UserFullName = r.User.FirstName + " " + r.User.LastName
            };
        }
    }
}
