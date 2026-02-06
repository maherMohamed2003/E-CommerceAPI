namespace E_CommerceApi.DTOs.Product
{
    public class AddProduct
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int DiscountPercentage { get; set; }

        public int QuantityInStock { get; set; }

        public string Description { get; set; }

        public int CategoryId { get; set; }

        public int SellerId { get; set; }

        public List<IFormFile> Images { get; set; }

    }
}
