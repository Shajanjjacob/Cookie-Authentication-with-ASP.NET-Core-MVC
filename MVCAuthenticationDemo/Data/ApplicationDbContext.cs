using Microsoft.EntityFrameworkCore;
using MVCAuthenticationDemo.Models;

namespace MVCAuthenticationDemo.Data
{
    public class ApplicationDbContext : DbContext
    {

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }
        public DbSet<User> Users { get; set; }
    }
}
