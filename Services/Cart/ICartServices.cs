using E_CommerceApi.DTOs.CartDTO;
using E_CommerceApi.DTOs.CartItemDTO;
using E_CommerceApi.Models;

namespace E_CommerceApi.Services.Cart
{
    public interface ICartServices
    {

        Task<DisplayCart> GetCurrentCartAsync();

        Task<DisplayCartItem> AddItemToCartAsync(int productId, int quantity);

        Task RemoveItemFromCartAsync( int productId);

        Task ClearCartAsync();

    }
}
