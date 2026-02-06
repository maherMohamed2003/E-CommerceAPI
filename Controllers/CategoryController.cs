using E_CommerceApi.DTOs.Category;
using E_CommerceApi.DTOs.CategoryDTO;
using E_CommerceApi.DTOs.Product;
using E_CommerceApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace E_CommerceApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = "Basic")]
    public class CategoryController : ControllerBase
    {
        private readonly Data.AppDbContext _db;
        public CategoryController(Data.AppDbContext db)
        {
            _db = db;
        }
        
    
        [HttpGet]
        [Route("GetCategories/")]
        public async Task<IActionResult> GetAllCategories()
        {
            var categories = _db.Categories.Select(c => new DisplayCategory
            {
                Name = c.Name,
                Description = c.Description,
                Products = c.Products.Select(p => new ProductViewFromCategory
                {
                    Name = p.Name,
                    Price = p.Price,
                    DiscountPercentage = p.DiscountPercentage,
                    QuantityInStock = p.QuantityInStock,
                    Description = p.Description

                }).ToList()
            }).ToList();
            return Ok(categories);
        }

        [HttpGet]
        [Route("GetCategoryById/{id}")]
        public async Task<IActionResult> GetCategoryById(int id)
        {
            var category = _db.Categories.Where(c => c.Id == id).Select(c => new DisplayCategory
            {
                Name = c.Name,
                Description = c.Description,
                Products = c.Products.Select(p => new ProductViewFromCategory
                {
                    Name = p.Name,
                    Price = p.Price,
                    DiscountPercentage = p.DiscountPercentage,
                    QuantityInStock = p.QuantityInStock,
                    Description = p.Description
                }).ToList()
            }).FirstOrDefault();
            if (category == null)
            {
                return NotFound("Not Found!");
            }
            return Ok(category);
        }

        [HttpGet]
        [Route("SearchAboutCategoriesByName/{name}")]
        public async Task<IActionResult> SearchAboutCategoriesByName(string name)
        {
            var cat = _db.Categories.Where(c => c.Name.ToLower().Contains(name.ToLower())).Select(c => new DisplayCategory
            {
                Name = c.Name,
                Description = c.Description,
                Products = c.Products.Select(p => new ProductViewFromCategory
                {
                    Name = p.Name,
                    Price = p.Price,
                    DiscountPercentage = p.DiscountPercentage,
                    QuantityInStock = p.QuantityInStock,
                    Description = p.Description
                }).ToList()
            }).ToList();

            if(cat == null)
                return NotFound("Not Found!");
            return Ok(cat);
        }
        
        [HttpPost]
        [Route("AddCategory/")]
        public async Task<IActionResult> AddCategory(AddCategory category)
        {
            var c = new Category
            {
                Name = category.Name,
                Description = category.Description
            };
            await _db.Categories.AddAsync(c);
            _db.SaveChanges();
            return Ok();
        }

        [HttpPut]
        [Route("UpdateCategory/{id}")]
        public async Task<IActionResult> UpdateCategory(int id , UpdateCategory upCat)
        {
            var cat = _db.Categories.FirstOrDefault(c => c.Id == id);
            if(cat == null)
                return NotFound("Not Found!");
            cat.Name = upCat.Name;
            cat.Description = upCat.Description;
            _db.SaveChanges();
            return Ok();
        }

        [HttpDelete]
        [Route("DeleteCategory/{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var cat = await _db.Categories.Include(c => c.Products)
                    .ThenInclude(r => r.Reviews)
                .Include(p => p.Products)
                    .ThenInclude(i => i.Images)
                .FirstOrDefaultAsync(c => c.Id == id);
            if(cat == null) 
                return NotFound("Not Found!");

            foreach (var product in cat.Products)
            {
                _db.ProductImages.RemoveRange(product.Images);
                _db.Reviews.RemoveRange(product.Reviews);
            }
            _db.RemoveRange(cat.Products);
            _db.Categories.Remove(cat);
            await _db.SaveChangesAsync();
            return Ok();
        }
    }
}
