using E_CommerceApi.DTOs.CartItemDTO;
using E_CommerceApi.Models;

namespace E_CommerceApi.DTOs.CartDTO
{
    public class DisplayCart
    {
        public string UserName { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public decimal TotalPrice { get; set; } 
        public List<DisplayCartItem> CartItems { get; set; } = null;
    }
}
