using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OpportunityOS.Web.Data;
using OpportunityOS.Web.Models;
using OpportunityOS.Web.Services;

namespace OpportunityOS.Web.Controllers
{
    public class OpportunitiesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IAIService _aiService;
        private readonly BusinessAnalysisAgent _businessAnalysisAgent;

        public OpportunitiesController(
            ApplicationDbContext context,
            IAIService aiService,
            BusinessAnalysisAgent businessAnalysisAgent)
        {
            _context = context;
            _aiService = aiService;
            _businessAnalysisAgent = businessAnalysisAgent;
        }

        public async Task<IActionResult> Index()
        {
            var opportunities = await _context.Opportunities
                .OrderByDescending(opportunity => opportunity.CreatedDate)
                .ToListAsync();

            return View(opportunities);
        }

        public async Task<IActionResult> Details(int id)
        {
            var opportunity = await _context.Opportunities
                .FirstOrDefaultAsync(item => item.Id == id);

            if (opportunity == null)
            {
                return NotFound();
            }

            return View(opportunity);
        }

        public async Task<IActionResult> CommandCenter(int id)
        {
            var opportunity = await _context.Opportunities
                .FirstOrDefaultAsync(item => item.Id == id);

            if (opportunity == null)
            {
                return NotFound();
            }

            var viewModel = new OpportunityCommandCenterViewModel
            {
                Opportunity = opportunity
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AnalyzeCommandCenter(int id)
        {
            var opportunity = await _context.Opportunities
                .FirstOrDefaultAsync(item => item.Id == id);

            if (opportunity == null)
            {
                return NotFound();
            }

            var viewModel = new OpportunityCommandCenterViewModel
            {
                Opportunity = opportunity
            };

            try
            {
                viewModel.Analysis =
                    await _businessAnalysisAgent.AnalyzeAsync(opportunity);
            }
            catch (Exception exception)
            {
                viewModel.ErrorMessage =
                    $"The business analysis could not be completed: {exception.Message}";
            }

            return View("CommandCenter", viewModel);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind(
                "Title,Category,ExpectedIncome,StartupCost,Difficulty," +
                "RiskLevel,Status,Description,Notes"
            )]
            Opportunity opportunity)
        {
            if (!ModelState.IsValid)
            {
                return View(opportunity);
            }

            opportunity.CreatedDate = DateTime.Now;

            _context.Opportunities.Add(opportunity);
            await _context.SaveChangesAsync();

            return RedirectToAction(
                nameof(Details),
                new { id = opportunity.Id }
            );
        }

        public async Task<IActionResult> Edit(int id)
        {
            var opportunity = await _context.Opportunities.FindAsync(id);

            if (opportunity == null)
            {
                return NotFound();
            }

            return View(opportunity);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind(
                "Id,Title,Category,ExpectedIncome,StartupCost,Difficulty," +
                "RiskLevel,Status,Description,Notes,CreatedDate"
            )]
            Opportunity opportunity)
        {
            if (id != opportunity.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(opportunity);
            }

            try
            {
                _context.Update(opportunity);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                var exists = await _context.Opportunities
                    .AnyAsync(item => item.Id == opportunity.Id);

                if (!exists)
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(
                nameof(Details),
                new { id = opportunity.Id }
            );
        }

        public async Task<IActionResult> Delete(int id)
        {
            var opportunity = await _context.Opportunities
                .FirstOrDefaultAsync(item => item.Id == id);

            if (opportunity == null)
            {
                return NotFound();
            }

            return View(opportunity);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var opportunity = await _context.Opportunities.FindAsync(id);

            if (opportunity != null)
            {
                _context.Opportunities.Remove(opportunity);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Analyze(int id)
        {
            var opportunity = await _context.Opportunities
                .FirstOrDefaultAsync(item => item.Id == id);

            if (opportunity == null)
            {
                return NotFound();
            }

            try
            {
                ViewBag.AIAnalysis =
                    await _aiService.AnalyzeOpportunityAsync(opportunity);
            }
            catch (Exception exception)
            {
                ViewBag.AIError =
                    $"The AI analysis could not be completed: {exception.Message}";
            }

            return View("Details", opportunity);
        }
    }
}