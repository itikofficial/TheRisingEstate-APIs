using Microsoft.EntityFrameworkCore;
using TheRisingEstate.Data.Models;
using DbContext = Microsoft.EntityFrameworkCore.DbContext;

namespace TheRisingEstate.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }



        public DbSet<Properties> Properties { get; set; }
        public DbSet<Property_types> Property_Types  { get; set; }
        public DbSet<Property_images> Property_Images  { get; set; }

    }
}
