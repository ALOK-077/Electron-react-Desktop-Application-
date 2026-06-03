using Microsoft.EntityFrameworkCore;
using UserFormAPI.Models;

namespace UserFormAPI.Data
{

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
    }

}
