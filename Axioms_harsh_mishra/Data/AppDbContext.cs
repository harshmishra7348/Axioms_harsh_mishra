using Microsoft.EntityFrameworkCore;

using Axioms_harsh_mishra.Models;

namespace Axioms_harsh_mishra.Data
{
    public class AppDbContext : DbContext
    {


        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<UserLogin> UserLogins { get; set; }
        public DbSet<Axioms_harsh_mishra.Models.Employee> Employee { get; set; } = default!;

    }
}
