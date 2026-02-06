using System.ComponentModel.DataAnnotations;

namespace E_CommerceApi.Models
{
    public class Product
    {
        public int Id { get; set; }
        
        public string Name { get; set; }
        
        [Range(1, int.MaxValue, ErrorMessage = "Price Is Must Be Positive!")]
        public decimal Price { get; set; }
        
        [Range(1, 99, ErrorMessage = "Value must be between 1 and 99")]
        public int DiscountPercentage { get; set; }
        
        public int QuantityInStock { get; set; }
        
        public string Description { get; set; }

        public int CategoryId { get; set; }
        
        public Category Category { get; set; }
        public int SellerId { get; set; }
        public User User { get; set; }
        public List<Review> Reviews { get; set; } = null;
        public List<ProductImages> Images { get; set; } = null;
        public List<CartItem> CartItems { get; set; } = null;

    }
}
