using Microsoft.EntityFrameworkCore;

namespace FeedBackend
{
    public class FeedDbContext : DbContext
    {
        public FeedDbContext(DbContextOptions<FeedDbContext> options) : base(options) { }
        public DbSet<Modell.User> Users { get; set; }
        public DbSet<Modell.Feed> Feeds { get; set; }

    }
}
