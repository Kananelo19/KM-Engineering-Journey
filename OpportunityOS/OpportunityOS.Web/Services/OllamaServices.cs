using System.Net.Http.Json;
using System.Text.Json;
using OpportunityOS.Web.Models;

namespace OpportunityOS.Web.Services
{
    public class OllamaService : IAIService
    {
        private readonly HttpClient _httpClient;

        public OllamaService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> AnalyzeOpportunityAsync(
            Opportunity opportunity)
        {
            var prompt = $"""
            You are OpportunityOS, an AI business analyst.

            Analyze this business opportunity:

            Title: {opportunity.Title}
            Category: {opportunity.Category}
            Expected Income: {opportunity.ExpectedIncome}
            Startup Cost: {opportunity.StartupCost}
            Difficulty: {opportunity.Difficulty}/10
            Risk Level: {opportunity.RiskLevel}
            Status: {opportunity.Status}
            Description: {opportunity.Description}
            Notes: {opportunity.Notes}

            Return a clear business analysis with these sections:

            1. Profitability
            2. Main Weaknesses
            3. Major Risks
            4. Revenue Strategies
            5. First 5 Execution Steps
            6. Final Recommendation

            Keep the answer practical, direct, and realistic.
            """;

            var request = new
            {
                model = "llama3.2",
                prompt,
                stream = false
            };

            var response = await _httpClient.PostAsJsonAsync(
                "http://localhost:11434/api/generate",
                request
            );

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();

                throw new Exception(
                    $"Ollama request failed: {error}"
                );
            }

            var json = await response.Content.ReadAsStringAsync();

            using var document = JsonDocument.Parse(json);

            if (!document.RootElement.TryGetProperty(
                    "response",
                    out var responseElement))
            {
                throw new Exception(
                    "Ollama returned an unexpected response."
                );
            }

            return responseElement.GetString()
                   ?? "No analysis was returned.";
        }
    }
}