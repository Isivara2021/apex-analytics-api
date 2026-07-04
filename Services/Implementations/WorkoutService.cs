using ApexAnalytics.API.Data;
using ApexAnalytics.API.DTOs;
using ApexAnalytics.API.Models;
using Microsoft.EntityFrameworkCore;

namespace ApexAnalytics.API.Services.Implementations
{
    public class WorkoutService : IWorkoutService
    {
        private readonly ApplicationDbContext _context;

        public WorkoutService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<WorkoutSessionDto> CreateSessionAsync(int userId, CreateWorkoutSessionDto dto)
        {
            var session = new WorkoutSession
            {
                UserId = userId,
                Date = dto.Date,
                WorkoutType = dto.WorkoutType,
                Notes = dto.Notes,
                DurationMinutes = dto.DurationMinutes
            };

            foreach (var exerciseDto in dto.Exercises)
            {
                var workoutExercise = new WorkoutExercise
                {
                    ExerciseId = exerciseDto.ExerciseId
                };

                foreach (var setDto in exerciseDto.Sets)
                {
                    workoutExercise.Sets.Add(new ExerciseSet
                    {
                        SetNumber = setDto.SetNumber,
                        Weight = setDto.Weight,
                        Reps = setDto.Reps,
                        RestSeconds = setDto.RestSeconds
                    });
                }

                session.WorkoutExercises.Add(workoutExercise);
            }

            _context.WorkoutSessions.Add(session);
            await _context.SaveChangesAsync();

            return await MapToDto(session.Id);
        }

        public async Task<List<WorkoutSessionDto>> GetHistoryAsync(int userId)
        {
            var sessionIds = await _context.WorkoutSessions
                .Where(s => s.UserId == userId)
                .OrderByDescending(s => s.Date)
                .Select(s => s.Id)
                .ToListAsync();

            var result = new List<WorkoutSessionDto>();
            foreach (var id in sessionIds)
            {
                var dto = await MapToDto(id);
                if (dto != null) result.Add(dto);
            }

            return result;
        }

        public async Task<WorkoutSessionDto?> GetSessionByIdAsync(int userId, int sessionId)
        {
            var session = await _context.WorkoutSessions
                .FirstOrDefaultAsync(s => s.Id == sessionId && s.UserId == userId);

            if (session == null) return null;

            return await MapToDto(sessionId);
        }

        public async Task<bool> DeleteSessionAsync(int userId, int sessionId)
        {
            var session = await _context.WorkoutSessions
                .FirstOrDefaultAsync(s => s.Id == sessionId && s.UserId == userId);

            if (session == null) return false;

            _context.WorkoutSessions.Remove(session);
            await _context.SaveChangesAsync();
            return true;
        }

        private async Task<WorkoutSessionDto> MapToDto(int sessionId)
        {
            var session = await _context.WorkoutSessions
                .Include(s => s.WorkoutExercises)
                    .ThenInclude(we => we.Exercise)
                .Include(s => s.WorkoutExercises)
                    .ThenInclude(we => we.Sets)
                .FirstAsync(s => s.Id == sessionId);

            var exerciseDtos = session.WorkoutExercises.Select(we =>
            {
                var setDtos = we.Sets.Select(s => new SetDto
                {
                    Id = s.Id,
                    SetNumber = s.SetNumber,
                    Weight = s.Weight,
                    Reps = s.Reps,
                    RestSeconds = s.RestSeconds
                }).OrderBy(s => s.SetNumber).ToList();

                var volume = we.Sets.Sum(s => s.Weight * s.Reps);

                return new WorkoutExerciseDto
                {
                    Id = we.Id,
                    ExerciseId = we.ExerciseId,
                    ExerciseName = we.Exercise.Name,
                    Sets = setDtos,
                    TotalVolume = volume
                };
            }).ToList();

            return new WorkoutSessionDto
            {
                Id = session.Id,
                Date = session.Date,
                WorkoutType = session.WorkoutType,
                Notes = session.Notes,
                DurationMinutes = session.DurationMinutes,
                Exercises = exerciseDtos,
                TotalVolume = exerciseDtos.Sum(e => e.TotalVolume)
            };
        }
    }
}