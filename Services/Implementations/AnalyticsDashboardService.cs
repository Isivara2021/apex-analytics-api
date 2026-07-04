using ApexAnalytics.API.Data;
using ApexAnalytics.API.DTOs;
using Microsoft.EntityFrameworkCore;

namespace ApexAnalytics.API.Services.Implementations
{
    public class AnalyticsDashboardService : IAnalyticsDashboardService
    {
        private readonly ApplicationDbContext _context;

        public AnalyticsDashboardService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardSummaryDto> GetDashboardAsync(int userId)
        {
            var sessions = await _context.WorkoutSessions
                .Where(s => s.UserId == userId)
                .Include(s => s.WorkoutExercises)
                    .ThenInclude(we => we.Exercise)
                        .ThenInclude(e => e.Category)
                .Include(s => s.WorkoutExercises)
                    .ThenInclude(we => we.Sets)
                .OrderBy(s => s.Date)
                .ToListAsync();

            var totalVolume = sessions
                .SelectMany(s => s.WorkoutExercises)
                .SelectMany(we => we.Sets)
                .Sum(set => set.Weight * set.Reps);

            // Training streak: consecutive days with at least one workout, counting back from most recent
            var streak = CalculateStreak(sessions.Select(s => s.Date.Date).Distinct().OrderByDescending(d => d).ToList());

            // Personal records: highest weight per exercise across all sets
            var personalRecords = sessions
                .SelectMany(s => s.WorkoutExercises.Select(we => new { Session = s, we }))
                .SelectMany(x => x.we.Sets.Select(set => new
                {
                    ExerciseName = x.we.Exercise.Name,
                    set.Weight,
                    set.Reps,
                    x.Session.Date
                }))
                .GroupBy(x => x.ExerciseName)
                .Select(g => g.OrderByDescending(x => x.Weight).First())
                .OrderByDescending(x => x.Weight)
                .Take(5)
                .Select(x => new PersonalRecordDto
                {
                    ExerciseName = x.ExerciseName,
                    Weight = x.Weight,
                    Reps = x.Reps,
                    Date = x.Date
                })
                .ToList();

            // Muscle group breakdown
            var muscleGroups = sessions
                .SelectMany(s => s.WorkoutExercises.Select(we => new { Session = s, we }))
                .GroupBy(x => x.we.Exercise.Category.Name)
                .Select(g =>
                {
                    var sessionDates = g.Select(x => x.Session.Date.Date).Distinct().ToList();
                    var volume = g.SelectMany(x => x.we.Sets).Sum(set => set.Weight * set.Reps);

                    double frequency = 0;
                    if (sessionDates.Count > 1)
                    {
                        var span = (sessionDates.Max() - sessionDates.Min()).Days;
                        var weeks = Math.Max(1, span / 7.0);
                        frequency = Math.Round(sessionDates.Count / weeks, 1);
                    }
                    else if (sessionDates.Count == 1)
                    {
                        frequency = 1;
                    }

                    return new MuscleGroupStatsDto
                    {
                        Category = g.Key,
                        SessionsCount = sessionDates.Count,
                        TotalVolume = volume,
                        TrainingFrequencyPerWeek = frequency
                    };
                })
                .OrderByDescending(m => m.TotalVolume)
                .ToList();

            var profile = await _context.FitnessProfiles.FirstOrDefaultAsync(p => p.UserId == userId);
            var latestBodyRecord = await _context.BodyRecords
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.Date)
                .FirstOrDefaultAsync();

            double? currentBmi = null;
            if (profile != null && latestBodyRecord != null)
            {
                var heightM = profile.Height / 100.0;
                currentBmi = Math.Round(latestBodyRecord.Weight / (heightM * heightM), 1);
            }

            return new DashboardSummaryDto
            {
                TotalWorkouts = sessions.Count,
                TrainingStreakDays = streak,
                TotalVolumeAllTime = totalVolume,
                CurrentWeight = latestBodyRecord?.Weight,
                CurrentBMI = currentBmi,
                TopPersonalRecords = personalRecords,
                MuscleGroupBreakdown = muscleGroups
            };
        }

        public async Task<ExerciseProgressDto?> GetExerciseProgressAsync(int userId, int exerciseId)
        {
            var exercise = await _context.Exercises.FindAsync(exerciseId);
            if (exercise == null) return null;

            var workoutExercises = await _context.WorkoutExercises
                .Where(we => we.ExerciseId == exerciseId && we.Session.UserId == userId)
                .Include(we => we.Session)
                .Include(we => we.Sets)
                .OrderBy(we => we.Session.Date)
                .ToListAsync();

            var history = workoutExercises.Select(we => new ExerciseProgressPointDto
            {
                Date = we.Session.Date,
                MaxWeight = we.Sets.Count > 0 ? we.Sets.Max(s => s.Weight) : 0,
                TotalVolume = we.Sets.Sum(s => s.Weight * s.Reps)
            }).ToList();

            var pr = workoutExercises
                .SelectMany(we => we.Sets)
                .Select(s => (double?)s.Weight)
                .DefaultIfEmpty(0)
                .Max() ?? 0;

            return new ExerciseProgressDto
            {
                ExerciseId = exercise.Id,
                ExerciseName = exercise.Name,
                History = history,
                PersonalRecord = pr
            };
        }

        private static int CalculateStreak(List<DateTime> distinctDescendingDates)
        {
            if (distinctDescendingDates.Count == 0) return 0;

            var today = DateTime.UtcNow.Date;
            var mostRecent = distinctDescendingDates[0];

            // If the most recent workout wasn't today or yesterday, streak is broken (0 active streak)
            if ((today - mostRecent).Days > 1) return 0;

            int streak = 1;
            for (int i = 0; i < distinctDescendingDates.Count - 1; i++)
            {
                var diff = (distinctDescendingDates[i] - distinctDescendingDates[i + 1]).Days;
                if (diff == 1)
                {
                    streak++;
                }
                else
                {
                    break;
                }
            }

            return streak;
        }
    }
}