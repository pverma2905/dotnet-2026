using Eccomerce.Models;
using Microsoft.EntityFrameworkCore;

namespace Eccomerce.Data
{
    public class EccomerceDataContext: DbContext
    {
        public EccomerceDataContext(DbContextOptions option) : base(option)
        {
            
        }

        public DbSet<User> Users { get; set; }
    }
}
