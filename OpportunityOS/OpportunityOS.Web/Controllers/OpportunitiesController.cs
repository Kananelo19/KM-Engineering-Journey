using Microsoft.AspNetCore.Mvc;
using OpportunityOS.Web.Models;

namespace OpportunityOS.Web.Controllers
{
    // Handles pages and actions related to income opportunities.
    public class OpportunitiesController : Controller
    {
        // Displays the page for creating a new opportunity.
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Opportunity opportunity)
        {
            Console.WriteLine("========== NEW OPPORTUNITY ==========");

            Console.WriteLine($"Title: {opportunity.Title}");
            Console.WriteLine($"Category: {opportunity.Category}");
            Console.WriteLine($"Expected Income: {opportunity.ExpectedIncome}");
            Console.WriteLine($"Description: {opportunity.Description}");

            Console.WriteLine("=====================================");

            return View();
        }
    }
}