using E_CommerceApi.DTOs.Images;
using E_CommerceApi.DTOs.Review;
using E_CommerceApi.Models;

namespace E_CommerceApi.DTOs.Product
{
    public class ProductDisplay
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int DiscountPercentage { get; set; }
        public int QuantityInStock { get; set; }
        public string Description { get; set; }
        public string CategoryName { get; set; }
        public string SellerName { get; set; }
        public List<ReviewDisplay> Reviews { get; set; } = null;
        public List<ImageDisplay> Images { get; set; } = null;
    }
}
