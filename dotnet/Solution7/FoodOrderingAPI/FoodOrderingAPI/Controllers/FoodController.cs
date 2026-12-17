
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FoodOrderingAPI.Data;
using FoodOrderingAPI.Models;

namespace FoodOrderingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FoodController : ControllerBase
    {
        private readonly FoodContext _context;

        public FoodController(FoodContext context)
        {
            _context = context;
        }

        // GET: api/Food
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Food>>> GetFoods()
        {
            return await _context.Foods.ToListAsync();
        }

        // GET: api/Food/1
        [HttpGet("{id}")]
        public async Task<ActionResult<Food>> GetFood(int id)
        {
            var food = await _context.Foods.FindAsync(id);

            if (food == null)
                return NotFound("Food not found!");

            return food;
        }

        // POST: api/Food
        [HttpPost]
        public async Task<ActionResult<Food>> AddFood(Food food)
        {
            _context.Foods.Add(food);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetFood),
                new { id = food.Id },
                food);
        }

        // PUT: api/Food/1
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateFood(int id, Food food)
        {
            if (id != food.Id)
                return BadRequest("ID mismatch!");

            _context.Entry(food).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Foods.Any(e => e.Id == id))
                    return NotFound("Food not found!");

                throw;
            }

            return NoContent();
        }

        // DELETE: api/Food/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFood(int id)
        {
            var food = await _context.Foods.FindAsync(id);

            if (food == null)
                return NotFound("Food not found!");

            _context.Foods.Remove(food);

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
