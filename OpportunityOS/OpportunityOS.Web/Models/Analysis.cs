namespace OpportunityOS.Web.Models
{
    public class OpportunityAnalysis
    {
        public int OpportunityScore { get; set; }

        public int ProfitPotential { get; set; }

        public int RiskScore { get; set; }

        public int CompetitionScore { get; set; }

        public int ConfidenceScore { get; set; }

        public decimal EstimatedStartupCost { get; set; }

        public decimal EstimatedMonthlyRevenue { get; set; }

        public decimal EstimatedMonthlyProfit { get; set; }

        public int EstimatedDaysToFirstRevenue { get; set; }

        public List<RevenueForecastPoint> RevenueForecast { get; set; }
            = new List<RevenueForecastPoint>();

        public List<BudgetAllocationItem> BudgetAllocation { get; set; }
            = new List<BudgetAllocationItem>();

        public List<RiskAnalysisItem> Risks { get; set; }
            = new List<RiskAnalysisItem>();

        public List<RecommendedAction> RecommendedActions { get; set; }
            = new List<RecommendedAction>();

        public string BestApproach { get; set; } = string.Empty;

        public string FinalRecommendation { get; set; } = string.Empty;
    }

    public class RevenueForecastPoint
    {
        public string Month { get; set; } = string.Empty;

        public decimal Revenue { get; set; }

        public decimal Profit { get; set; }
    }

    public class BudgetAllocationItem
    {
        public string Category { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public int Percentage { get; set; }
    }

    public class RiskAnalysisItem
    {
        public string Risk { get; set; } = string.Empty;

        public int Score { get; set; }

        public string Level { get; set; } = string.Empty;

        public string Solution { get; set; } = string.Empty;
    }

    public class RecommendedAction
    {
        public int Priority { get; set; }

        public string Action { get; set; } = string.Empty;

        public string Reason { get; set; } = string.Empty;

        public decimal EstimatedRevenueImpact { get; set; }

        public int EstimatedDays { get; set; }
    }
}