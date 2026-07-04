using ApexAnalytics.API.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApexAnalytics.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SeedController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public SeedController(ApplicationDbContext context)
        {
            _context = context;
        }

        // POST /api/seed/exercises
        [HttpPost("exercises")]
        public async Task<IActionResult> SeedExercises()
        {
            if (await _context.ExerciseCategories.AnyAsync())
                return BadRequest("Exercise data already seeded.");

            var categories = ExerciseSeedData.GetCategories();
            _context.ExerciseCategories.AddRange(categories);
            await _context.SaveChangesAsync();

            var categoryIds = categories.ToDictionary(c => c.Name, c => c.Id);
            var exercises = ExerciseSeedData.GetExercises(categoryIds);
            _context.Exercises.AddRange(exercises);
            await _context.SaveChangesAsync();

            return Ok(new { categoriesAdded = categories.Count, exercisesAdded = exercises.Count });
        }
    }
}