using E_CommerceApi.DTOs.Product;

namespace E_CommerceApi.DTOs.CategoryDTO
{
    public class DisplayCategory
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public List<ProductViewFromCategory> Products { get; set; }
    }
}
