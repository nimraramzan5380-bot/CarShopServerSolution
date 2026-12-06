using Microsoft.EntityFrameworkCore;
namespace CarShopServer.Data
{
    public class AppdbContest : DbContext
    {
        public AppdbContest(DbContextOptions<AppdbContest> options) : base(options)
        {
        }
        public DbSet<CarShopSharedLibrary.Models.Products> Products { get; set; } = default!;
    }
}
