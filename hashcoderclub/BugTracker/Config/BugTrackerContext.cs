using Microsoft.EntityFrameworkCore;

namespace BugTracker.Config
{
    public class BugTrackerContext:DbContext
    {
        public BugTrackerContext(DbContextOptions options):base(options)
        {
            
        }

        public DbSet<Models.BugModel> Bugs { get; set; }
    }
}
