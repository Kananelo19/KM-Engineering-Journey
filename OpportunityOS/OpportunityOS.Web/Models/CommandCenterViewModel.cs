namespace OpportunityOS.Web.Models
{
    public class OpportunityCommandCenterViewModel
    {
        public Opportunity Opportunity { get; set; } = new();

        public OpportunityAnalysis? Analysis { get; set; }

        public string? ErrorMessage { get; set; }

        public bool HasAnalysis => Analysis != null;
    }
}