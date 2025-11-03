using Microsoft.EntityFrameworkCore;

namespace PortfolioFinal.DB
{
    public class DbCon : DbContext
    {
        public DbCon(DbContextOptions<DbCon> options) : base(options) { }

        public DbSet<WebSite> WebSites { get; set; }
    }
}
