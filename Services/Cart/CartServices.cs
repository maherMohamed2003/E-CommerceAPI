using E_CommerceApi.Data;
using E_CommerceApi.DTOs.CartDTO;
using E_CommerceApi.DTOs.CartItemDTO;
using E_CommerceApi.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace E_CommerceApi.Services.Cart
{
    public class CartServices : ICartServices
    {
        private readonly AppDbContext _db;
        private readonly ILogger<CartServices> _logger;
        private readonly IHttpContextAccessor _httpContext;
        public CartServices(AppDbContext db, ILogger<CartServices> logger, IHttpContextAccessor httpContext)
        {
            _db = db;
            _logger = logger;
            _httpContext = httpContext;
        }
        public async Task<DisplayCartItem> AddItemToCartAsync(int productId, int quantity)
        {
            var NowUser = await _db.Users.Include(c => c.Cart).FirstOrDefaultAsync(u => u.FirstName + " " + u.LastName == _httpContext.HttpContext.User.Identity.Name);
            if(NowUser == null)
            {
                return null;
            }


            var product =  _db.Products.Include(p => p.Images).FirstOrDefault(x => x.Id == productId);
            if (product == null)
                return null;


            var newCartItem = new CartItem
            {
                ProductId = productId,
                Quantity = quantity,
                AddedAt = DateTime.Now,
                CartId = NowUser.Cart.Id,
                UnitPrice = product.Price
            };
            var check = await _db.CartItems.FirstOrDefaultAsync(c => c.ProductId == newCartItem.ProductId && c.CartId == newCartItem.CartId);
            if (check != null)
            {
                check.Quantity += quantity;
            }
            else
            {
                await _db.CartItems.AddAsync(newCartItem);
            }
            await _db.SaveChangesAsync();
            var addedItem = await _db.CartItems
                .Where(ci => ci.CartId == NowUser.Cart.Id && ci.ProductId == productId)
                .Select(ci => new DisplayCartItem
                {
                    ProductName = ci.Product.Name,
                    Quantity = ci.Quantity,
                    Image = ci.Product.Images
                        .Select(i => i.Image)
                        .FirstOrDefault()
                })
                .FirstOrDefaultAsync();
            return addedItem;
        }
        public async Task ClearCartAsync()
        {
                var NowUser = await _db.Users.Include(c => c.Cart).FirstOrDefaultAsync(u => u.FirstName + " " + u.LastName == _httpContext.HttpContext.User.Identity.Name);
                if(NowUser == null)
                {
                    return;
                }
                var cartItems = _db.CartItems.Where(ci => ci.CartId == NowUser.Cart.Id);
                _db.CartItems.RemoveRange(cartItems);
                await _db.SaveChangesAsync();
        }

        public async Task<DisplayCart> GetCurrentCartAsync()
        {
            var username = _httpContext.HttpContext.User.Identity.Name;

            var cart = await _db.Carts
                .Where(c => c.User.FirstName+" "+c.User.LastName == username)
                .Select(c => new DisplayCart
                {
                    UserName = c.User.Username,
                    CreatedAt = c.CreatedAt,
                    TotalPrice = c.CartItems.Sum(i => i.UnitPrice * i.Quantity),
                    CartItems = c.CartItems.Select(i => new DisplayCartItem
                    {
                        ProductName = i.Product.Name,
                        Quantity = i.Quantity,
                        Image = i.Product.Images
                            .Select(x => x.Image)
                            .FirstOrDefault()
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            return cart;

        }

        public async Task RemoveItemFromCartAsync(int productId)
        {
            var user = _httpContext.HttpContext.User.Identity.Name;

            var userFromDB = await _db.Users.Include(x => x.Cart).Where(u => u.FirstName+" "+u.LastName == user).FirstOrDefaultAsync();
            if (userFromDB == null)
            {
                return;
            }

            var cartItem = await _db.CartItems.FirstOrDefaultAsync(ci => ci.Cart.UserId == userFromDB.Id && ci.ProductId == productId);
            if(cartItem == null)
            {
                return;
            }
            _db.CartItems.Remove(cartItem);
            await _db.SaveChangesAsync();
        }
    }
}
