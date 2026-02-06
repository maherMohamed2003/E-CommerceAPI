namespace E_CommerceApi.DTOs.CartItemDTO
{
    public class DisplayCartItem
    {
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public byte[] Image { get; set; }
    }
}
