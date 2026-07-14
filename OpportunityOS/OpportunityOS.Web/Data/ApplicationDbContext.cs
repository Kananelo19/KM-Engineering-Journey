using Microsoft.EntityFrameworkCore;
using OpportunityOS.Web.Models;

namespace OpportunityOS.Web.Data
{
    // Connects the application models to the database. 
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options) 
            : base(options)
        {
        }

        public DbSet<Opportunity> Opportunities { get; set; }
    }
}