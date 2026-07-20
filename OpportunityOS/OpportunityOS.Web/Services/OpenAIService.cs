using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using OpportunityOS.Web.Models;

namespace OpportunityOS.Web.Services
{
    public class OpenAIService : IAIService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public OpenAIService(
            HttpClient httpClient,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<string> AnalyzeOpportunityAsync(
            Opportunity opportunity)
        {
            var apiKey = _configuration["OpenAI:ApiKey"];

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new InvalidOperationException(
                    "The OpenAI API key is missing.");
            }

            var prompt = $"""
                You are a practical business analyst inside OpportunityOS.

                Analyze this income opportunity:

                Title: {opportunity.Title}
                Category: {opportunity.Category}
                Description: {opportunity.Description}
                Expected Income: {opportunity.ExpectedIncome:C}
                Startup Cost: {opportunity.StartupCost:C}
                Difficulty: {opportunity.Difficulty}/10
                Risk Level: {opportunity.RiskLevel}
                Current Status: {opportunity.Status}
                Notes: {opportunity.Notes}

                Give a realistic analysis using these exact sections:

                OPPORTUNITY SCORE
                Give a score from 1 to 100 and explain it briefly.

                STRENGTHS
                List the strongest parts of the opportunity.

                WEAKNESSES
                List the main weaknesses or missing information.

                REVENUE STRATEGY
                Explain realistic ways this opportunity could make money.

                RISKS
                Explain the biggest risks.

                FIRST 10 ACTION STEPS
                Give ten practical actions the user should take next.

                Be direct, specific, realistic, and easy to understand.
                Do not guarantee income or success.
                """;

            var requestBody = new
            {
                model = "gpt-5.6-luna",
                input = prompt
            };

            var json = JsonSerializer.Serialize(requestBody);

            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                "https://api.openai.com/v1/responses");

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", apiKey);

            request.Content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json");

            using var response = await _httpClient.SendAsync(request);

            var responseJson = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException(
                    $"OpenAI request failed: {responseJson}");
            }

            using var document = JsonDocument.Parse(responseJson);

            if (!document.RootElement.TryGetProperty(
                    "output",
                    out var output))
            {
                throw new InvalidOperationException(
                    "OpenAI returned no output.");
            }

            foreach (var outputItem in output.EnumerateArray())
            {
                if (!outputItem.TryGetProperty(
                        "content",
                        out var content))
                {
                    continue;
                }

                foreach (var contentItem in content.EnumerateArray())
                {
                    var type = contentItem
                        .GetProperty("type")
                        .GetString();

                    if (type == "output_text")
                    {
                        return contentItem
                            .GetProperty("text")
                            .GetString() ?? "";
                    }
                }
            }

            throw new InvalidOperationException(
                "OpenAI returned no text analysis.");
        }
    }
}