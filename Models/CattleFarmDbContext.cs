using Microsoft.EntityFrameworkCore;

namespace CattleFarm.Models
{
    public class CattleFarmDbContext : DbContext
    {
        public CattleFarmDbContext(DbContextOptions<CattleFarmDbContext> options)
            : base(options)
        {
        }

        public DbSet<Cattle> Cattles { get; set; }
    }
}