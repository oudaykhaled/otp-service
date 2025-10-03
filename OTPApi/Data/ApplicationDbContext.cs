using Microsoft.EntityFrameworkCore;
using OTPApi.Data.Configuration;
using OTPApi.Data.Entities;

namespace OTPApi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new ApplicationRefConfiguration());
            modelBuilder.ApplyConfiguration(new PhoneConfiguration());
        }
        public DbSet<Phone> Phones { get; set; }
        public DbSet<ApplicationRef> ApplicationRefs { get; set; }
        

    }
}
