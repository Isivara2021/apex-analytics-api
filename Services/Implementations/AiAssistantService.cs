using System.Text;
using System.Text.Json;
using ApexAnalytics.API.Data;
using ApexAnalytics.API.DTOs;
using Microsoft.EntityFrameworkCore;

namespace ApexAnalytics.API.Services.Implementations
{
    public class AiAssistantService : IAiAssistantService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly IAnalyticsDashboardService _dashboardService;

        public AiAssistantService(
            ApplicationDbContext context,
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            IAnalyticsDashboardService dashboardService)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _dashboardService = dashboardService;
        }

        public async Task<AiInsightDto> GenerateInsightAsync(int userId)
        {
            var dashboard = await _dashboardService.GetDashboardAsync(userId);

            if (dashboard.TotalWorkouts == 0)
            {
                return new AiInsightDto
                {
                    Insight = "You haven't logged any workouts yet. Log a few sessions and check back here for personalized insights about your training progress."
                };
            }

            var prompt = BuildPrompt(dashboard);
            var insight = await CallGroqApiAsync(prompt);

            return new AiInsightDto { Insight = insight };
        }

        private string BuildPrompt(DashboardSummaryDto dashboard)
        {
            var sb = new StringBuilder();
            sb.AppendLine("You are a knowledgeable, encouraging fitness coach analyzing a user's gym data. Based on the following data, write a short analysis (3-5 sentences) covering their progress and one specific, actionable recommendation. Be specific with numbers where possible. Do not use markdown formatting, just plain text.");
            sb.AppendLine();
            sb.AppendLine($"Total workouts logged: {dashboard.TotalWorkouts}");
            sb.AppendLine($"Current training streak: {dashboard.TrainingStreakDays} days");
            sb.AppendLine($"Total volume lifted all-time: {dashboard.TotalVolumeAllTime}kg");

            if (dashboard.CurrentWeight.HasValue)
                sb.AppendLine($"Current body weight: {dashboard.CurrentWeight}kg");
            if (dashboard.CurrentBMI.HasValue)
                sb.AppendLine($"Current BMI: {dashboard.CurrentBMI}");

            if (dashboard.TopPersonalRecords.Any())
            {
                sb.AppendLine("Personal records:");
                foreach (var pr in dashboard.TopPersonalRecords)
                    sb.AppendLine($"- {pr.ExerciseName}: {pr.Weight}kg x {pr.Reps} reps");
            }

            if (dashboard.MuscleGroupBreakdown.Any())
            {
                sb.AppendLine("Muscle group training breakdown:");
                foreach (var mg in dashboard.MuscleGroupBreakdown)
                    sb.AppendLine($"- {mg.Category}: {mg.SessionsCount} sessions, {mg.TotalVolume}kg total volume, {mg.TrainingFrequencyPerWeek}x/week frequency");
            }

            return sb.ToString();
        }

        private async Task<string> CallGroqApiAsync(string prompt)
        {
            var apiKey = _configuration["Groq:ApiKey"];
            var model = _configuration["Groq:Model"] ?? "llama-3.3-70b-versatile";

            var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri("https://api.groq.com/openai/v1/");
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

            var requestBody = new
            {
                model = model,
                messages = new[]
                {
                    new { role = "user", content = prompt }
                },
                temperature = 0.7,
                max_tokens = 300
            };

            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("chat/completions", content);
            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Groq API error: {response.StatusCode} - {responseBody}");
            }

            using var doc = JsonDocument.Parse(responseBody);
            var insight = doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();

            return insight ?? "Unable to generate insight at this time.";
        }
    }
}