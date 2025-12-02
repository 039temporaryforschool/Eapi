using EApi.Data;
using Microsoft.EntityFrameworkCore;

namespace EApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<People> Peoples => Set<People>();
    }
}
