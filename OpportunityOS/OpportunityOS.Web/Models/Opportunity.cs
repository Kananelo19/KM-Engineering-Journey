using System.ComponentModel.DataAnnotations;

namespace OpportunityOS.Web.Models
{
    // Represents one income-producing opportunity.
    public class Opportunity
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = "";

        [Required]
        public string Category { get; set; } = "";

        [Range(0, double.MaxValue)]
        public decimal ExpectedIncome { get; set; }

        public string Description { get; set; } = "";

        // Estimated money needed to get started.
        [Range(0, double.MaxValue)]
        public decimal StartupCost { get; set; }

        // Difficulty from 1–10.
        [Range(1, 10)]
        public int Difficulty { get; set; }

        // Low, Medium, High.
        public string RiskLevel { get; set; } = "Low";

        // Idea, Researching, Building, Launched, Completed.
        public string Status { get; set; } = "Idea";

        // Extra notes about the opportunity.
        public string Notes { get; set; } = "";

        // Automatically records when the opportunity was created.
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}