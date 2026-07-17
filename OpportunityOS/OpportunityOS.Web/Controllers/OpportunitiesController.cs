using Microsoft.AspNetCore.Mvc;
using OpportunityOS.Web.Data;
using OpportunityOS.Web.Models;

namespace OpportunityOS.Web.Controllers
{
    // Handles pages and actions related to income opportunities.
    public class OpportunitiesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OpportunitiesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Displays all saved opportunities.
        public IActionResult Index()
        {
            var opportunities = _context.Opportunities.ToList();

            return View(opportunities);
        }

        // Displays the page for creating a new opportunity.
        public IActionResult Create()
        {
            return View();
        }

        // Saves a new opportunity.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Opportunity opportunity)
        {
            if (!ModelState.IsValid)
            {
                return View(opportunity);
            }

            _context.Opportunities.Add(opportunity);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        // Opens the edit page with the selected opportunity.
        public IActionResult Edit(int id)
        {
            var opportunity = _context.Opportunities.Find(id);

            if (opportunity == null)
            {
                return NotFound();
            }

            return View(opportunity);
        }

        // Saves changes to an existing opportunity.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Opportunity opportunity)
        {
            if (!ModelState.IsValid)
            {
                return View(opportunity);
            }

            _context.Opportunities.Update(opportunity);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        // Deletes the selected opportunity.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var opportunity = _context.Opportunities.Find(id);

            if (opportunity == null)
            {
                return NotFound();
            }

            _context.Opportunities.Remove(opportunity);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}