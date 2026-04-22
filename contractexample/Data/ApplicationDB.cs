using Microsoft.EntityFrameworkCore;
using contractexample.Models;

namespace contractexample.Data
{
    public class ApplicationDB : DbContext
    {
        public ApplicationDB(DbContextOptions<ApplicationDB> options)
        : base(options)
        {
        }

        // DbSets for your entities
        public DbSet<Contract> Contracts { get; set; }
    }
}
