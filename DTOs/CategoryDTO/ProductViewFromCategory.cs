namespace E_CommerceApi.DTOs.CategoryDTO
{
    public class ProductViewFromCategory
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int DiscountPercentage { get; set; }
        public int QuantityInStock { get; set; }
        public string Description { get; set; }
    }
}
