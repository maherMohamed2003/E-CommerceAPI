namespace E_CommerceApi.DTOs.ProductDTO
{
    public class UpdateProduct 
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int DiscountPercentage { get; set; }
        public int QuantityInStock { get; set; }
        public string Description { get; set; }
        public int CategoryId { get; set; }
    }
}
