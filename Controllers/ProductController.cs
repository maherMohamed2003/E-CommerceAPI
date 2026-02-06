using E_CommerceApi.Data;
using E_CommerceApi.DTOs.Images;
using E_CommerceApi.DTOs.Product;
using E_CommerceApi.DTOs.ProductDTO;
using E_CommerceApi.DTOs.Review;
using E_CommerceApi.DTOs.ReviewDTO;
using E_CommerceApi.Models;
using E_CommerceApi.Services.Product;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace E_CommerceApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _repo;

        public ProductController(IProductService repo)
        {
            _repo = repo;
        }

        [HttpGet]
        [Route("GetAllProducts/")]
        public async Task<IActionResult> GetAllProducts()
        {
           var products = await _repo.GetAllProductsAsync();
            if(products == null || products.Count == 0)
                return NotFound("No Products Found!");
            return Ok(products);

        }

        [HttpGet]
        [Route("GetOneProduct/{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var product = await _repo.GetProductByIdAsync(id);
            if (product == null)
                return NotFound("The Product Is Not Found!");
            return Ok(product);
        }
        [HttpGet]
        [Route("ProductsForUser/{userId}")]
        public async Task<IActionResult> GetProductsForUser(int userId)
        {
            var products = await _repo.GetProductsForUserAsync(userId);
            if (products == null || products.Count == 0)
            {
                return NotFound("No products found for the specified user.");
            }
            return Ok(products);
        }

        [HttpPost]
        [Route("AddProduct/")]
        public async Task<IActionResult> AddProduct(AddProduct prod)
        {
            var Add = await _repo.AddProductAsync(prod);
            if (Add == null)
                return BadRequest("Could not add the product. Please check the provided data.");
            return Ok(await _repo.AddProductAsync(prod));
        }

        [HttpPut]
        [Route("UpdateProduct/{id}")]
        public async Task<IActionResult> EditProduct(int id, UpdateProduct update)
        {
            var display = await _repo.EditProductAsync(id, update);
            if (display == null)
                return NotFound("Product not found");
            return Ok(display);
        }

        [HttpDelete]
        [Route("DeleteProduct/{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            if(!await _repo.DeleteProductAsync(id))
                return NotFound("Product not found");
            return Ok();
        }

        [HttpPost]
        [Route("AddReview/{id}")]
        [Authorize(AuthenticationSchemes = "Basic")]
        public async Task<IActionResult> AddReview(int id, AddReview rev)
        {
            return Ok(await _repo.AddReviewAsync(id,rev));
        }

        [HttpGet]
        [Route("GetAllProductReviews/{id}")]
        public async Task<IActionResult> GetAllProductReviews(int id)
        {
            var reviews = await _repo.GetAllProductReviewsAsync(id);
            if (reviews == null || reviews.Count == 0)
                return NotFound("No reviews found for this product.");
            return Ok(reviews);
        }

        [HttpPut]
        [Route("UpdateReview/{id}")]
        public async Task<IActionResult> UpdateReview(int id, [FromForm] UpdateReview uprev)
        {
           var rev = await _repo.UpdateReviewAsync(id, uprev);
           if (rev == null)
               return NotFound("Review not found");
           return Ok(rev);
        }

        [HttpDelete]
        [Route("DeleteReview/{id}")]
        public async Task<IActionResult> DeleteReview(int id)
        {
            if(!await _repo.DeleteReviewAsync(id))
                return NotFound("Review not found");
            return Ok();
        }

        [HttpGet]
        [Route("SearchAboutProduct/")]
        public async Task<IActionResult> SearchAboutProduct(string name)
        {
            var products = await _repo.SearchAboutProductAsync(name);
            if (products == null || products.Count == 0)
                return NotFound("No products found matching the search criteria.");
            return Ok(products);
        }

        [HttpPost]
        [Route("AddStock/{id}")]
        public async Task<IActionResult> AddStock(int id , int quentity)
        {
            return Ok(await _repo.AddStockAsync(id,quentity));
        }

        [HttpPost]
        [Route("RemoveStock/{id}")]
        public async Task<IActionResult> RemoveStock(int id , int quentity)
        {
            var product = await _repo.RemoveStockAsync(id,quentity);
            if (product == null)
                return NotFound("Product not found or insufficient stock.");
            return Ok(product);

        }

        [HttpPost]
        [Route("AddImages/{prodId}")]
        public async Task<IActionResult> AddImage(int prodId , List<IFormFile> images)
        {
            
            return Ok(await _repo.AddImageAsync(prodId , images));
        }

        [HttpDelete]
        [Route("DeleteImage/{imageId}")]
        public async Task<IActionResult> DeleteImage(int imageId)
        {
            if(await _repo.DeleteImageAsync(imageId))
                return Ok();
            else
                return NotFound("Image Not Found!");
        }


    }
}
