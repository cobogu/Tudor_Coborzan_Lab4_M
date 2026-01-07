using Microsoft.EntityFrameworkCore;
using Tudor_Coborzan_Lab4_M.Models;

namespace Tudor_Coborzan_Lab4_M.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
        {
        }
        public DbSet<PredictionHistory> PredictionHistories { get; set; }
    }
}
