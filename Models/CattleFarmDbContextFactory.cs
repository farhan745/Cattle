using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace CattleFarm.Models
{
    public class CattleFarmDbContextFactory : IDesignTimeDbContextFactory<CattleFarmDbContext>
    {
        public CattleFarmDbContext CreateDbContext(string[] args)
        {
            // ✅ সরাসরি project folder এর path দাও
            var basePath = Path.Combine(Directory.GetCurrentDirectory());

            var config = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            var optionsBuilder = new DbContextOptionsBuilder<CattleFarmDbContext>();
            optionsBuilder.UseSqlServer(config.GetConnectionString("DefaultConnection"));

            return new CattleFarmDbContext(optionsBuilder.Options);
        }
    }
}