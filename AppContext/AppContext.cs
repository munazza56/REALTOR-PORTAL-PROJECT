using Microsoft.EntityFrameworkCore;
using REALTOR_E_PROJECT.Models;

namespace REALTOR_E_PROJECT.AppContext
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options)
        {
        }
        public DbSet<SignUp> Users { get; set; }
        public DbSet<CategoryListing> CategoryListings { get; set; }
        public DbSet<PrivateSeller> privateSellers { get; set; }
        public DbSet<Agent> Agents { get; set; }
        public DbSet<Payment> Payments { get; set; }

    }
}
