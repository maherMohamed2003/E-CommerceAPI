using E_CommerceApi.Data;
using E_CommerceApi.DTOs.Images;
using E_CommerceApi.DTOs.Product;
using E_CommerceApi.DTOs.ProductDTO;
using E_CommerceApi.DTOs.Review;
using E_CommerceApi.DTOs.ReviewDTO;
using E_CommerceApi.Models;
using E_CommerceApi.UsedFunctions;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace E_CommerceApi.Services.Product
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _db;
        private readonly ILogger<ProductService> _logger;
        private readonly IHttpContextAccessor _httpcontext;

        public ProductService(AppDbContext db, ILogger<ProductService> logger, IHttpContextAccessor httpcontext)
        {
            _db = db;
            _logger = logger;
            _httpcontext = httpcontext;
        }

        public async Task<ProductDisplay> AddProductAsync(AddProduct prod)
        {
            var cat = await _db.Categories.FirstOrDefaultAsync(x => x.Id == prod.CategoryId);
            if (cat == null) return null;

            var user = await _db.Users.FirstOrDefaultAsync(x => x.Id == prod.SellerId);
            if (user == null) return null;

            var newProduct = new Models.Product
            {
                Name = prod.Name,
                Price = prod.Price,
                Description = prod.Description,
                DiscountPercentage = prod.DiscountPercentage,
                QuantityInStock = prod.QuantityInStock,
                CategoryId = prod.CategoryId,
                SellerId = prod.SellerId
            };
            await _db.Products.AddAsync(newProduct);
            await _db.SaveChangesAsync();

            foreach (var imageFile in prod.Images)
            {
                using var stream = new MemoryStream();
                await imageFile.CopyToAsync(stream);
                await _db.ProductImages.AddAsync(new ProductImages
                {
                    ProductId = newProduct.Id,
                    Image = stream.ToArray()
                });
            }
            await _db.SaveChangesAsync();

            return await GetProductByIdAsync(newProduct.Id);
        }

        public async Task<ProductDisplay> AddImageAsync(int prodId, List<IFormFile> images)
        {
            var productExists = await _db.Products.AnyAsync(p => p.Id == prodId);
            if (!productExists) return null;

            foreach (var item in images)
            {
                using var stream = new MemoryStream();
                await item.CopyToAsync(stream);
                await _db.ProductImages.AddAsync(new ProductImages
                {
                    ProductId = prodId,
                    Image = stream.ToArray()
                });
            }
            await _db.SaveChangesAsync();

            return await GetProductByIdAsync(prodId);
        }

        public async Task<ProductDisplay> AddStockAsync(int id, int quantity)
        {
            var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (product == null) return null;

            product.QuantityInStock += quantity;
            await _db.SaveChangesAsync();

            return await GetProductByIdAsync(id);
        }

        public async Task<ProductDisplay> RemoveStockAsync(int id, int quantity)
        {
            var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (product == null || product.QuantityInStock < quantity) return null;

            product.QuantityInStock -= quantity;
            await _db.SaveChangesAsync();

            return await GetProductByIdAsync(id);
        }

        public async Task<ProductDisplay> EditProductAsync(int id, UpdateProduct update)
        {
            var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (product == null) return null;

            product.Name = update.Name;
            product.Price = update.Price;
            product.Description = update.Description;
            product.DiscountPercentage = update.DiscountPercentage;
            product.QuantityInStock = update.QuantityInStock;
            product.CategoryId = update.CategoryId;

            await _db.SaveChangesAsync();

            return await GetProductByIdAsync(id);
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (product == null) return false;

            var images = _db.ProductImages.Where(i => i.ProductId == id);
            var reviews = _db.Reviews.Where(r => r.ProductId == id);

            _db.ProductImages.RemoveRange(images);
            _db.Reviews.RemoveRange(reviews);
            _db.Products.Remove(product);

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteImageAsync(int imageId)
        {
            var image = await _db.ProductImages.FirstOrDefaultAsync(i => i.Id == imageId);
            if (image == null) return false;

            _db.ProductImages.Remove(image);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteReviewAsync(int id)
        {
            var review = await _db.Reviews.FirstOrDefaultAsync(r => r.Id == id);
            if (review == null) return false;

            _db.Reviews.Remove(review);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<List<ProductDisplay>> GetAllProductsAsync()
        {
            var products = await _db.Products
                .Select(p => new ProductDisplay
                {
                    Name = p.Name,
                    Price = p.Price,
                    DiscountPercentage = p.DiscountPercentage,
                    QuantityInStock = p.QuantityInStock,
                    Description = p.Description,
                    CategoryName = p.Category.Name,
                    SellerName = p.User.FirstName + " " + p.User.LastName,
                    Reviews = p.Reviews.Select(r => new ReviewDisplay
                    {
                        Comment = r.Comment,
                        CreatedAt = r.CreatedAt,
                        UserFullName = r.User.FirstName + " " + r.User.LastName
                    }).ToList(),
                    Images = p.Images.Select(i => new ImageDisplay
                    {
                        Image = i.Image
                    }).ToList()
                })
                .ToListAsync();

            return products.Any() ? products : null;
        }

        public async Task<ProductDisplay> GetProductByIdAsync(int id)
        {
            var product = await _db.Products
                .Where(p => p.Id == id)
                .Select(p => new ProductDisplay
                {
                    Name = p.Name,
                    Price = p.Price,
                    DiscountPercentage = p.DiscountPercentage,
                    QuantityInStock = p.QuantityInStock,
                    Description = p.Description,
                    CategoryName = p.Category.Name,
                    SellerName = p.User.FirstName + " " + p.User.LastName,
                    Reviews = p.Reviews.Select(r => new ReviewDisplay
                    {
                        Comment = r.Comment,
                        CreatedAt = r.CreatedAt,
                        UserFullName = r.User.FirstName + " " + r.User.LastName
                    }).ToList(),
                    Images = p.Images.Select(i => new ImageDisplay
                    {
                        Image = i.Image
                    }).ToList()
                })
                .FirstOrDefaultAsync();
            if(product == null) return null;

            return product;
        }

        public async Task<List<ProductDisplay>> GetProductsForUserAsync(int userId)
        {
            var products = await _db.Products
                .Where(p => p.SellerId == userId)
                .Select(p => new ProductDisplay
                {
                    Name = p.Name,
                    Price = p.Price,
                    DiscountPercentage = p.DiscountPercentage,
                    QuantityInStock = p.QuantityInStock,
                    Description = p.Description,
                    CategoryName = p.Category.Name,
                    SellerName = p.User.FirstName + " " + p.User.LastName,
                    Reviews = p.Reviews.Select(r => new ReviewDisplay
                    {
                        Comment = r.Comment,
                        CreatedAt = r.CreatedAt,
                        UserFullName = r.User.FirstName + " " + r.User.LastName
                    }).ToList(),
                    Images = p.Images.Select(i => new ImageDisplay
                    {
                        Image = i.Image
                    }).ToList()
                })
                .ToListAsync();

            return products.Any() ? products : null;
        }

        public async Task<List<ProductDisplay>> SearchAboutProductAsync(string name)
        {
            var products = await _db.Products
                .Where(p => p.Name.ToLower().Contains(name.ToLower()))
                .Select(p => new ProductDisplay
                {
                    Name = p.Name,
                    Price = p.Price,
                    DiscountPercentage = p.DiscountPercentage,
                    QuantityInStock = p.QuantityInStock,
                    Description = p.Description,
                    CategoryName = p.Category.Name,
                    SellerName = p.User.FirstName + " " + p.User.LastName,
                    Reviews = p.Reviews.Select(r => new ReviewDisplay
                    {
                        Comment = r.Comment,
                        CreatedAt = r.CreatedAt,
                        UserFullName = r.User.FirstName + " " + r.User.LastName
                    }).ToList(),
                    Images = p.Images.Select(i => new ImageDisplay
                    {
                        Image = i.Image
                    }).ToList()
                })
                .ToListAsync();

            return products.Any() ? products : null;
        }

        public async Task<ReviewDisplay> AddReviewAsync(int id, AddReview rev)
        {
            var productExists = await _db.Products.AnyAsync(p => p.Id == id);
            if (!productExists) return null;

            var username = _httpcontext.HttpContext.User.Identity.Name;
            var user = await _db.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.FirstName+" "+u.LastName == username);
            if (user == null)
                return null;
            var review = new Review
            {
                ProductId = id,
                UserId = user.Id,
                Comment = rev.Comment,
                CreatedAt = rev.CreatedAt
            };

            await _db.Reviews.AddAsync(review);
            await _db.SaveChangesAsync();

            var result = await _db.Reviews
                .Where(r => r.Id == review.Id)
                .Select(r => new ReviewDisplay
                {
                    Comment = r.Comment,
                    CreatedAt = r.CreatedAt,
                    UserFullName = r.User.FirstName + " " + r.User.LastName
                })
                .FirstOrDefaultAsync();

            return result;
        }

        public async Task<List<ReviewDisplay>> GetAllProductReviewsAsync(int id)
        {
            var reviews = await _db.Reviews
                .Where(r => r.ProductId == id)
                .Select(r => new ReviewDisplay
                {
                    Comment = r.Comment,
                    CreatedAt = r.CreatedAt,
                    UserFullName = r.User.FirstName + " " + r.User.LastName
                })
                .ToListAsync();

            return reviews.Any() ? reviews : null;
        }

        public async Task<ReviewDisplay> UpdateReviewAsync(int id, UpdateReview uprev)
        {
            var review = await _db.Reviews.FirstOrDefaultAsync(r => r.Id == id);
            if (review == null) return null;

            review.Comment = uprev.Comment;
            review.CreatedAt = System.DateTime.Now;
            await _db.SaveChangesAsync();

            var result = await _db.Reviews
                .Where(r => r.Id == id)
                .Select(r => new ReviewDisplay
                {
                    Comment = r.Comment,
                    CreatedAt = r.CreatedAt,
                    UserFullName = r.User.FirstName + " " + r.User.LastName
                })
                .FirstOrDefaultAsync();

            return result;
        }
    }
}
