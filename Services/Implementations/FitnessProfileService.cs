using ApexAnalytics.API.Data;
using ApexAnalytics.API.DTOs;
using ApexAnalytics.API.Models;
using Microsoft.EntityFrameworkCore;

namespace ApexAnalytics.API.Services.Implementations
{
    public class FitnessProfileService : IFitnessProfileService
    {
        private readonly ApplicationDbContext _context;

        public FitnessProfileService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<FitnessProfileDto?> GetProfileAsync(int userId)
        {
            var profile = await _context.FitnessProfiles
                .FirstOrDefaultAsync(p => p.UserId == userId);

            if (profile == null) return null;

            return MapToDto(profile);
        }

        public async Task<FitnessProfileDto> CreateOrUpdateProfileAsync(int userId, CreateProfileDto dto)
        {
            var profile = await _context.FitnessProfiles
                .FirstOrDefaultAsync(p => p.UserId == userId);

            if (profile == null)
            {
                profile = new FitnessProfile { UserId = userId };
                _context.FitnessProfiles.Add(profile);
            }

            profile.Age = dto.Age;
            profile.Gender = dto.Gender;
            profile.Height = dto.Height;
            profile.Weight = dto.Weight;
            profile.TrainingExperience = dto.TrainingExperience;
            profile.Goal = dto.Goal;

            await _context.SaveChangesAsync();

            return MapToDto(profile);
        }

        private static FitnessProfileDto MapToDto(FitnessProfile profile)
        {
            var heightM = profile.Height / 100.0;
            var bmi = heightM > 0 ? Math.Round(profile.Weight / (heightM * heightM), 1) : 0;

            return new FitnessProfileDto
            {
                Id = profile.Id,
                Age = profile.Age,
                Gender = profile.Gender,
                Height = profile.Height,
                Weight = profile.Weight,
                BMI = bmi,
                TrainingExperience = profile.TrainingExperience,
                Goal = profile.Goal
            };
        }
    }
}