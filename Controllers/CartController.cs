using E_CommerceApi.Services.Cart;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_CommerceApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = "Basic")]
    public class CartController : ControllerBase
    {
        private readonly IHttpContextAccessor _http;
        private readonly ICartServices _repo;
        public CartController(IHttpContextAccessor http, ICartServices repo)
        {
            _http = http;
            _repo = repo;
        }
        [HttpGet]
        [Route("mine/")]
        public async Task<IActionResult> GetCartItems()
        {
            var display = await _repo.GetCurrentCartAsync();
            if(display == null)
                return NotFound("Cart not found");
            return Ok(display);
        }

        [HttpPost]
        [Route("add-item/")]
        public async Task<IActionResult> AddItemToCart([FromQuery] int productId, [FromQuery] int quantity)
        {
            var addedItem = await _repo.AddItemToCartAsync(productId, quantity);
            if(addedItem == null)
                return NotFound("Unable to add item to cart");
            return Ok(addedItem);
        }
   
        [HttpDelete]
        [Route("ClearCart/")]
        public async Task<IActionResult> ClearCart()
        {
            await _repo.ClearCartAsync();
            return Ok();
        }

        [HttpDelete]
        [Route("DeleteItem/")]
        public async Task<IActionResult> RemoveItemFromCart([FromQuery] int productId)
        {
            await _repo.RemoveItemFromCartAsync(productId);
            return Ok();
        }
    }
}
