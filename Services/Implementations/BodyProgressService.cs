using ApexAnalytics.API.Data;
using ApexAnalytics.API.DTOs;
using ApexAnalytics.API.Models;
using Microsoft.EntityFrameworkCore;

namespace ApexAnalytics.API.Services.Implementations
{
    public class BodyProgressService : IBodyProgressService
    {
        private readonly ApplicationDbContext _context;

        public BodyProgressService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<BodyRecordDto> AddRecordAsync(int userId, CreateBodyRecordDto dto)
        {
            var record = new BodyRecord
            {
                UserId = userId,
                Date = dto.Date,
                Weight = dto.Weight,
                Chest = dto.Chest,
                Waist = dto.Waist,
                Arms = dto.Arms,
                Legs = dto.Legs,
                Shoulders = dto.Shoulders
            };

            _context.BodyRecords.Add(record);
            await _context.SaveChangesAsync();

            var bmi = await CalculateBmiAsync(userId, record.Weight);

            return MapToDto(record, bmi);
        }

        public async Task<BodyProgressSummaryDto> GetSummaryAsync(int userId)
        {
            var records = await _context.BodyRecords
                .Where(r => r.UserId == userId)
                .OrderBy(r => r.Date)
                .ToListAsync();

            var profile = await _context.FitnessProfiles
                .FirstOrDefaultAsync(p => p.UserId == userId);

            double? heightM = profile != null ? profile.Height / 100.0 : null;

            var historyDtos = records.Select(r => MapToDto(
                r,
                heightM.HasValue ? Math.Round(r.Weight / (heightM.Value * heightM.Value), 1) : (double?)null
            )).ToList();

            if (records.Count == 0)
            {
                return new BodyProgressSummaryDto
                {
                    CurrentWeight = 0,
                    CurrentBMI = null,
                    WeightChange = 0,
                    AverageMonthlyChange = 0,
                    TotalRecords = 0,
                    History = historyDtos
                };
            }

            var first = records.First();
            var last = records.Last();
            var weightChange = Math.Round(last.Weight - first.Weight, 2);

            var monthsSpan = Math.Max(1, (last.Date - first.Date).Days / 30.0);
            var avgMonthlyChange = Math.Round(weightChange / monthsSpan, 2);

            return new BodyProgressSummaryDto
            {
                CurrentWeight = last.Weight,
                CurrentBMI = historyDtos.Last().BMI,
                WeightChange = weightChange,
                AverageMonthlyChange = avgMonthlyChange,
                TotalRecords = records.Count,
                History = historyDtos
            };
        }

        public async Task<bool> DeleteRecordAsync(int userId, int recordId)
        {
            var record = await _context.BodyRecords
                .FirstOrDefaultAsync(r => r.Id == recordId && r.UserId == userId);

            if (record == null) return false;

            _context.BodyRecords.Remove(record);
            await _context.SaveChangesAsync();
            return true;
        }

        private async Task<double?> CalculateBmiAsync(int userId, double weight)
        {
            var profile = await _context.FitnessProfiles
                .FirstOrDefaultAsync(p => p.UserId == userId);

            if (profile == null) return null;

            var heightM = profile.Height / 100.0;
            return Math.Round(weight / (heightM * heightM), 1);
        }

        private static BodyRecordDto MapToDto(BodyRecord record, double? bmi)
        {
            return new BodyRecordDto
            {
                Id = record.Id,
                Date = record.Date,
                Weight = record.Weight,
                BMI = bmi,
                Chest = record.Chest,
                Waist = record.Waist,
                Arms = record.Arms,
                Legs = record.Legs,
                Shoulders = record.Shoulders
            };
        }
    }
}