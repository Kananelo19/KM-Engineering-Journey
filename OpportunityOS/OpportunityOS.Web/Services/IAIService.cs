using OpportunityOS.Web.Models;

namespace OpportunityOS.Web.Services
{
    public interface IAIService
    {
        Task<string> AnalyzeOpportunityAsync(Opportunity opportunity);
    }
}