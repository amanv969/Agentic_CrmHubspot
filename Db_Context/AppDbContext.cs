using Microsoft.EntityFrameworkCore;

namespace Agentic_CrmHubspot.Db_Context
{
    public class AppDbContext: DbContext
    {
        public DbSet<Db_Helper.UserToken> UserTokens { get; set; }
        public DbSet<Db_Helper.User> User { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }

    }
}
