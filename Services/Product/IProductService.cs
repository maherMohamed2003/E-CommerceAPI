using E_CommerceApi.DTOs.Product;
using E_CommerceApi.DTOs.ProductDTO;
using E_CommerceApi.DTOs.Review;
using E_CommerceApi.DTOs.ReviewDTO;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace E_CommerceApi.Services.Product
{
    public interface IProductService
    {
        Task<List<ProductDisplay>> GetAllProductsAsync();

        Task<ProductDisplay> GetProductByIdAsync(int id);

        Task<List<ProductDisplay>> GetProductsForUserAsync(int userId);

        Task<ProductDisplay> AddProductAsync(AddProduct prod);

        Task<ProductDisplay> EditProductAsync(int id, UpdateProduct update);

        Task<bool> DeleteProductAsync(int id);

        Task<ReviewDisplay> AddReviewAsync(int id, AddReview rev);

        Task<List<ReviewDisplay>> GetAllProductReviewsAsync(int id);

        Task<ReviewDisplay> UpdateReviewAsync(int id, UpdateReview uprev);

        Task<bool> DeleteReviewAsync(int id);

        Task<List<ProductDisplay>> SearchAboutProductAsync(string name);

        Task<ProductDisplay> AddStockAsync(int id, int quantity);

        Task<ProductDisplay> RemoveStockAsync(int id, int quantity);

        Task<ProductDisplay> AddImageAsync(int prodId, List<IFormFile> images);

        Task<bool> DeleteImageAsync(int imageId);
    }
}
