using ACXIOM_ERP_SHAKSHI.Models;
using Microsoft.EntityFrameworkCore;

namespace ACXIOM_ERP_SHAKSHI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
    }
}
