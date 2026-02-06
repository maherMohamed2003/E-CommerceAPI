namespace E_CommerceApi.Models
{
    public class ProductImages
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public byte[] Image { get; set; }
        public Product Product { get; set; }
    }
}
