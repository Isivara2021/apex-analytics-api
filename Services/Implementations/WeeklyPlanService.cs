using ApexAnalytics.API.Data;
using ApexAnalytics.API.DTOs;
using ApexAnalytics.API.Models;
using Microsoft.EntityFrameworkCore;

namespace ApexAnalytics.API.Services.Implementations
{
    public class WeeklyPlanService : IWeeklyPlanService
    {
        private readonly ApplicationDbContext _context;

        public WeeklyPlanService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<WeeklyPlanDto> CreatePlanAsync(int userId, CreateWeeklyPlanDto dto)
        {
            var plan = new WeeklyPlan
            {
                UserId = userId,
                Name = dto.Name
            };

            foreach (var dayDto in dto.Days)
            {
                var planDay = new PlanDay
                {
                    DayOfWeek = dayDto.DayOfWeek,
                    Label = dayDto.Label
                };

                foreach (var exDto in dayDto.Exercises)
                {
                    planDay.PlanExercises.Add(new PlanExercise
                    {
                        ExerciseId = exDto.ExerciseId,
                        TargetSets = exDto.TargetSets,
                        TargetReps = exDto.TargetReps
                    });
                }

                plan.PlanDays.Add(planDay);
            }

            _context.WeeklyPlans.Add(plan);
            await _context.SaveChangesAsync();

            return await MapToDto(plan.Id);
        }

        public async Task<List<WeeklyPlanDto>> GetPlansAsync(int userId)
        {
            var planIds = await _context.WeeklyPlans
                .Where(p => p.UserId == userId)
                .Select(p => p.Id)
                .ToListAsync();

            var result = new List<WeeklyPlanDto>();
            foreach (var id in planIds)
            {
                var dto = await MapToDto(id);
                if (dto != null) result.Add(dto);
            }

            return result;
        }

        public async Task<WeeklyPlanDto?> GetPlanByIdAsync(int userId, int planId)
        {
            var plan = await _context.WeeklyPlans
                .FirstOrDefaultAsync(p => p.Id == planId && p.UserId == userId);

            if (plan == null) return null;

            return await MapToDto(planId);
        }

        public async Task<bool> DeletePlanAsync(int userId, int planId)
        {
            var plan = await _context.WeeklyPlans
                .FirstOrDefaultAsync(p => p.Id == planId && p.UserId == userId);

            if (plan == null) return false;

            _context.WeeklyPlans.Remove(plan);
            await _context.SaveChangesAsync();
            return true;
        }

        private async Task<WeeklyPlanDto> MapToDto(int planId)
        {
            var plan = await _context.WeeklyPlans
                .Include(p => p.PlanDays)
                    .ThenInclude(d => d.PlanExercises)
                        .ThenInclude(pe => pe.Exercise)
                .FirstAsync(p => p.Id == planId);

            var dayDtos = plan.PlanDays.Select(d => new PlanDayDto
            {
                Id = d.Id,
                DayOfWeek = d.DayOfWeek,
                Label = d.Label,
                Exercises = d.PlanExercises.Select(pe => new PlanExerciseDto
                {
                    Id = pe.Id,
                    ExerciseId = pe.ExerciseId,
                    ExerciseName = pe.Exercise.Name,
                    TargetSets = pe.TargetSets,
                    TargetReps = pe.TargetReps
                }).ToList()
            }).ToList();

            return new WeeklyPlanDto
            {
                Id = plan.Id,
                Name = plan.Name,
                Days = dayDtos
            };
        }
    }
}