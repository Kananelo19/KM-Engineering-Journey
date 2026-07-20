using System.Net.Http.Json;
using System.Text.Json;
using OpportunityOS.Web.Models;

namespace OpportunityOS.Web.Services
{
    public class BusinessAnalysisAgent
    {
        private readonly HttpClient _httpClient;

        public BusinessAnalysisAgent(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.Timeout = TimeSpan.FromMinutes(5);
        }

        public async Task<OpportunityAnalysis> AnalyzeAsync(
            Opportunity opportunity)
        {
            var prompt = $$"""
            You are the OpportunityOS Business Analysis Agent.

            Your job is to evaluate this business opportunity and identify
            the most realistic route for the user to generate revenue.

            Do not provide generic business advice.

            Calculate realistic estimates, identify weaknesses, recommend
            profitable approaches, control startup costs and prioritize the
            actions most likely to produce the first paying customer.

            BUSINESS OPPORTUNITY

            Title: {{opportunity.Title}}
            Category: {{opportunity.Category}}
            User Expected Income: {{opportunity.ExpectedIncome}}
            User Startup Cost: {{opportunity.StartupCost}}
            Difficulty: {{opportunity.Difficulty}} out of 10
            Risk Level: {{opportunity.RiskLevel}}
            Status: {{opportunity.Status}}
            Description: {{opportunity.Description}}
            Notes: {{opportunity.Notes}}

            IMPORTANT RULES

            Do not copy example values, actions, risks, forecasts or wording.

            Every value must be created specifically for the business opportunity above.

            The revenue forecast must be realistic for this exact business.

            The startup budget must reflect what this exact business actually needs.

            Recommended actions must mention the specific business, customer,
            service, product or market.

            BestApproach must contain a complete opportunity-specific strategy.

            FinalRecommendation must clearly say whether the user should
            pursue, test, modify or avoid the opportunity.

            If information is missing, make conservative assumptions.

            Return only valid JSON using exactly these property names:

            {
              "opportunityScore": 0,
              "profitPotential": 0,
              "riskScore": 0,
              "competitionScore": 0,
              "confidenceScore": 0,
              "estimatedStartupCost": 0,
              "estimatedMonthlyRevenue": 0,
              "estimatedMonthlyProfit": 0,
              "estimatedDaysToFirstRevenue": 0,
              "revenueForecast": [
                {
                  "month": "",
                  "revenue": 0,
                  "profit": 0
                }
              ],
              "budgetAllocation": [
                {
                  "category": "",
                  "amount": 0,
                  "percentage": 0
                }
              ],
              "risks": [
                {
                  "risk": "",
                  "score": 0,
                  "level": "",
                  "solution": ""
                }
              ],
              "recommendedActions": [
                {
                  "priority": 0,
                  "action": "",
                  "reason": "",
                  "estimatedRevenueImpact": 0,
                  "estimatedDays": 0
                }
              ],
              "bestApproach": "",
              "finalRecommendation": ""

            }
            REQUIREMENTS

            All scores must be whole numbers between 0 and 100.

            Risk score means:
            0 is very low risk.
            100 is extremely high risk.

            Revenue forecast must contain exactly six months.

            Budget percentages must total exactly 100.

            Include at least three risks.

            Include exactly five recommended actions.

            Recommended actions must be specific to this business idea.

            The first action must be the highest-value action the user
            should take immediately.

            Estimated revenue impact must contain numbers only.

            Estimated days must contain whole numbers only.

            Use conservative financial estimates when information is missing.

            Do not assume that a startup cost of zero is realistic.

            Do not include markdown.

            Do not include code fences.

            Do not include comments outside the JSON.

            Return JSON only.
                        BestApproach and FinalRecommendation cannot be empty.

            Do not repeat any instruction text inside the response.

            Do not reuse the numbers shown in the JSON structure.

            The analysis must directly reference the opportunity title,
            description, category or target customer.

            RevenueForecast must contain exactly six items.

            RecommendedActions must contain exactly five items.
            """;

            var request = new
            {
                model = "llama3.2",
                prompt,
                stream = false,
                format = "json",
                options = new
                {
                    temperature = 0.2,
                    num_predict = 1800
                }
            };

            using var response = await _httpClient.PostAsJsonAsync(
                "http://localhost:11434/api/generate",
                request
            );

            var responseBody =
                await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(
                    $"Ollama business analysis failed: {responseBody}"
                );
            }

            using var ollamaDocument =
                JsonDocument.Parse(responseBody);

            if (!ollamaDocument.RootElement.TryGetProperty(
                    "response",
                    out var generatedResponse))
            {
                throw new Exception(
                    "Ollama did not return the expected response field."
                );
            }

            var analysisJson = generatedResponse.GetString();

            System.IO.File.WriteAllText(
                 "ollama-response.json",
                 analysisJson ?? "EMPTY"
            );

            if (string.IsNullOrWhiteSpace(analysisJson))
            {
                throw new Exception(
                    "Ollama returned an empty business analysis."
                );
            }

            var serializerOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            OpportunityAnalysis? analysis;

            try
            {
                analysis =
                    JsonSerializer.Deserialize<OpportunityAnalysis>(
                        analysisJson,
                        serializerOptions
                    );
            }
            catch (JsonException exception)
            {
                throw new Exception(
                    "OpportunityOS received invalid analysis data from Ollama.",
                    exception
                );
            }

            if (analysis == null)
            {
                throw new Exception(
                    "OpportunityOS could not create the business analysis."
                );
            }

            ValidateAndNormalizeAnalysis(analysis);

            return analysis;
        }

        private static void ValidateAndNormalizeAnalysis(
            OpportunityAnalysis analysis)
        {
            analysis.OpportunityScore =
                ClampScore(analysis.OpportunityScore);

            analysis.ProfitPotential =
                ClampScore(analysis.ProfitPotential);

            analysis.RiskScore =
                ClampScore(analysis.RiskScore);

            analysis.CompetitionScore =
                ClampScore(analysis.CompetitionScore);

            analysis.ConfidenceScore =
                ClampScore(analysis.ConfidenceScore);

            analysis.EstimatedStartupCost =
                Math.Max(0, analysis.EstimatedStartupCost);

            analysis.EstimatedMonthlyRevenue =
                Math.Max(0, analysis.EstimatedMonthlyRevenue);

            analysis.EstimatedMonthlyProfit =
                Math.Max(0, analysis.EstimatedMonthlyProfit);

            analysis.EstimatedDaysToFirstRevenue =
                Math.Max(1, analysis.EstimatedDaysToFirstRevenue);

            analysis.RevenueForecast ??=
                new List<RevenueForecastPoint>();

            analysis.BudgetAllocation ??=
                new List<BudgetAllocationItem>();

            analysis.Risks ??=
                new List<RiskAnalysisItem>();

            analysis.RecommendedActions ??=
                new List<RecommendedAction>();
            if (analysis.RevenueForecast.Count == 0)
            {
                decimal monthlyRevenue = Math.Max(500m, analysis.EstimatedMonthlyRevenue);
                decimal monthlyProfit = Math.Max(100m, analysis.EstimatedMonthlyProfit);

                analysis.RevenueForecast = new List<RevenueForecastPoint>();

            for (int month = 1; month <= 6; month++)
            {
                    analysis.RevenueForecast.Add(new RevenueForecastPoint
                    {
                        Month = $"Month {month}",
                        Revenue = Math.Round(monthlyRevenue * month / 6m, 2), 
                        Profit = Math.Round(monthlyProfit * month / 6m, 2)
                    });
                }
            }
            
            if (analysis.RevenueForecast.Count == 0)
            {
                decimal startup = Math.Max(100m, analysis.EstimatedStartupCost);

                analysis.BudgetAllocation = new List<BudgetAllocationItem>
                {
                    new BudgetAllocationItem
                    {
                        Category = "Equipment",
                        Amount = Math.Round(startup * 0.40m, 2),
                        Percentage = 40
                    },
                    new BudgetAllocationItem
                    {
                        Category = "Marketing",
                        Amount = Math.Round(startup * 0.25m, 2),
                        Percentage = 25
                    },
                    new BudgetAllocationItem
                    {
                        Category = "Operations",
                        Amount = Math.Round(startup * 0.20m, 2),
                        Percentage = 20
                    },
                    new BudgetAllocationItem
                    {
                        Category = "Emergency Reserve",
                        Amount = Math.Round(startup * 0.15m, 2),
                        Percentage = 15
                    }
                };
            }

            foreach (var forecast in analysis.RevenueForecast)
            {
                forecast.Revenue =
                    Math.Max(0, forecast.Revenue);

                forecast.Profit =
                    Math.Max(0, forecast.Profit);
            }

            foreach (var budgetItem in analysis.BudgetAllocation)
            {
                budgetItem.Amount =
                    Math.Max(0, budgetItem.Amount);

                budgetItem.Percentage =
                    Math.Clamp(budgetItem.Percentage, 0, 100);
            }

            foreach (var risk in analysis.Risks)
            {
                risk.Score = ClampScore(risk.Score);

                if (string.IsNullOrWhiteSpace(risk.Level))
                {
                    risk.Level = GetRiskLevel(risk.Score);
                }
            }

            analysis.RecommendedActions =
                analysis.RecommendedActions
                    .OrderBy(action => action.Priority)
                    .Take(5)
                    .ToList();

            foreach (var action in analysis.RecommendedActions)
            {
                action.EstimatedRevenueImpact =
                    Math.Max(0, action.EstimatedRevenueImpact);

                action.EstimatedDays =
                    Math.Max(1, action.EstimatedDays);
            }
        }

        private static int ClampScore(int score)
        {
            return Math.Clamp(score, 0, 100);
        }

        private static string GetRiskLevel(int score)
        {
            if (score >= 70)
            {
                return "High";
            }

            if (score >= 35)
            {
                return "Medium";
            }

            return "Low";
        }
    }
}