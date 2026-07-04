using ApexAnalytics.API.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApexAnalytics.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExerciseController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ExerciseController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET /api/exercise
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? category,
            [FromQuery] string? difficulty,
            [FromQuery] string? search)
        {
            var query = _context.Exercises
                .Include(e => e.Category)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(category))
                query = query.Where(e => e.Category.Name == category);

            if (!string.IsNullOrWhiteSpace(difficulty))
                query = query.Where(e => e.Difficulty == difficulty);

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(e => e.Name.ToLower().Contains(search.ToLower()) ||
                                         e.PrimaryMuscles.ToLower().Contains(search.ToLower()));

            var exercises = await query
                .OrderBy(e => e.Category.Name)
                .ThenBy(e => e.Name)
                .Select(e => new
                {
                    e.Id,
                    e.Name,
                    e.Equipment,
                    e.Difficulty,
                    e.PrimaryMuscles,
                    e.SecondaryMuscles,
                    e.Description,
                    e.Instructions,
                    e.CommonMistakes,
                    e.Benefits,
                    e.CategoryId,
                    Category = new { e.Category.Id, e.Category.Name }
                })
                .ToListAsync();

            return Ok(exercises);
        }

        // GET /api/exercise/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var exercise = await _context.Exercises
                .Include(e => e.Category)
                .Where(e => e.Id == id)
                .Select(e => new
                {
                    e.Id,
                    e.Name,
                    e.Equipment,
                    e.Difficulty,
                    e.PrimaryMuscles,
                    e.SecondaryMuscles,
                    e.Description,
                    e.Instructions,
                    e.CommonMistakes,
                    e.Benefits,
                    e.CategoryId,
                    Category = new { e.Category.Id, e.Category.Name }
                })
                .FirstOrDefaultAsync();

            if (exercise == null) return NotFound();
            return Ok(exercise);
        }

        // GET /api/exercise/categories
        [HttpGet("categories")]
        public async Task<IActionResult> GetCategories()
        {
            var categories = await _context.ExerciseCategories
                .OrderBy(c => c.Name)
                .ToListAsync();
            return Ok(categories);
        }
    }
}