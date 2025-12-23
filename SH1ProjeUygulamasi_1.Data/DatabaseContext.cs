using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using SH1ProjeUygulamasi_1.Core.Entities;

namespace SH1ProjeUygulamasi_1.Data
{
    public class DatabaseContext : DbContext
    {
        public DbSet<Category> Categories  { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Slider> Sliders  { get; set; }
        public DbSet<User> Users  { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB; database=SH1ProjeUygulamasi_1; integrated security=true; TrustServerCertificate=True;").ConfigureWarnings(warnings => warnings.Ignore(RelationalEventId.PendingModelChangesWarning));
        }

        private object ConfigureWarnings(Func<object, object> value)
        {
            throw new NotImplementedException();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasData(
                new User()
                {
                    Id = 1,
                    CreateDate = DateTime.Now,
                    Name = "Test",
                    Email = "admin@yahoo.co",
                    IsActive = true,
                    IsAdmin = true,
                    Password = "Pass123"





                }
                );
               
        }
    }
}
