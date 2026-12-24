
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using FoodOrdering.Models;
using FoodOrdering.DTOs;

namespace FoodOrdering.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class FoodController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public FoodController(
            AppDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // PUBLIC FOOD MENU
        [AllowAnonymous]
        [HttpGet("menu")]
        public async Task<IActionResult> GetMenu()
        {
            var foods = await _context.Foods.ToListAsync();

            return Ok(ResultHelper.Success(foods.Select(f => new
            {
                f.Fid,
                f.Name,
                f.Price,
                f.Description,
                ImageUrl = string.IsNullOrEmpty(f.Image)
                    ? null
                    : $"{Request.Scheme}://{Request.Host}/foodImages/{f.Image}"
            })));
        }

        // GET ALL FOODS
        [HttpGet]
        public async Task<IActionResult> GetAllFoods()
        {
            var foods = await _context.Foods.ToListAsync();

            return Ok(ResultHelper.Success(foods));
        }

        // GET FOOD BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetFood(int id)
        {
            var food = await _context.Foods.FindAsync(id);

            if (food == null)
                return NotFound(
                    ResultHelper.Failure<object>("Food not found")
                );

            return Ok(ResultHelper.Success(food));
        }

        // ADD FOOD WITH IMAGE UPLOAD
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> AddFood(
            [FromForm] FoodCreateDto dto)
        {
            if (dto.Image == null || dto.Image.Length == 0)
                return BadRequest(
                    ResultHelper.Failure<object>(
                        "Please upload a food image"
                    )
                );

            var allowedExtensions = new[]
            {
                ".jpg", ".jpeg", ".png", ".webp"
            };

            var extension = Path.GetExtension(
                dto.Image.FileName
            ).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
                return BadRequest(
                    ResultHelper.Failure<object>(
                        "Only JPG, JPEG, PNG and WEBP images are allowed"
                    )
                );

            if (dto.Image.Length > 5 * 1024 * 1024)
                return BadRequest(
                    ResultHelper.Failure<object>(
                        "Image size must be less than 5 MB"
                    )
                );

            var webRoot = _environment.WebRootPath
                ?? Path.Combine(_environment.ContentRootPath, "wwwroot");

            var uploadFolder = Path.Combine(
                webRoot, "foodImages"
            );

            Directory.CreateDirectory(uploadFolder);

            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadFolder, fileName);

            using (var stream = new FileStream(
                filePath, FileMode.Create))
            {
                await dto.Image.CopyToAsync(stream);
            }

            var food = new Food
            {
                Name = dto.Name,
                Price = dto.Price,
                Description = dto.Description,
                Image = fileName
            };

            _context.Foods.Add(food);
            await _context.SaveChangesAsync();

            return Ok(ResultHelper.Success(new
            {
                message = "Food added successfully!",
                food.Fid,
                food.Name,
                food.Price,
                food.Description,
                ImageUrl = $"{Request.Scheme}://{Request.Host}/foodImages/{fileName}"
            }));
        }

        // UPDATE FOOD DETAILS
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateFood(
            int id, Food updatedFood)
        {
            var food = await _context.Foods.FindAsync(id);

            if (food == null)
                return NotFound(
                    ResultHelper.Failure<object>("Food not found")
                );

            food.Name = updatedFood.Name;
            food.Price = updatedFood.Price;
            food.Description = updatedFood.Description;

            await _context.SaveChangesAsync();

            return Ok(ResultHelper.Success(new
            {
                message = "Food updated successfully!"
            }));
        }

        // DELETE FOOD
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFood(int id)
        {
            var food = await _context.Foods.FindAsync(id);

            if (food == null)
                return NotFound(
                    ResultHelper.Failure<object>("Food not found")
                );

            _context.Foods.Remove(food);
            await _context.SaveChangesAsync();

            return Ok(ResultHelper.Success(new
            {
                message = "Food deleted successfully!"
            }));
        }

        // SEARCH FOOD
        [HttpGet("search")]
        public async Task<IActionResult> SearchFood(string name)
        {
            var foods = await _context.Foods
                .Where(f => f.Name != null && f.Name.Contains(name))
                .ToListAsync();

            return Ok(ResultHelper.Success(foods));
        }

        // FILTER FOOD BY PRICE
        [HttpGet("price")]
        public async Task<IActionResult> FilterByPrice(
            decimal maxPrice)
        {
            var foods = await _context.Foods
                .Where(f => f.Price <= maxPrice)
                .ToListAsync();

            return Ok(ResultHelper.Success(foods));
        }
    }
}
