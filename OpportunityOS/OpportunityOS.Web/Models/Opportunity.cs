namespace OpportunityOS.Web.Models
{
    // Represents one income-producing opportunity.
    public class Opportunity
    {
        public int Id { get; set; }

        public string Title { get; set; } = "";

        public string Category { get; set; } = "";

        public decimal ExpectedIncome { get; set; }

        public string Description { get; set; } = "";
    }
}