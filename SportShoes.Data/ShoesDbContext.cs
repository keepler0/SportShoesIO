using Microsoft.EntityFrameworkCore;
using SportShoes.Entities;

namespace SportShoes.Data
{
    public class ShoesDbContext : DbContext
    {
        public DbSet<Size> Sizes { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<Sport> Sports { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<SportShoe> SportShoes { get; set; }
        
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Data Source=.; 
                                          Initial Catalog= SportShoesIO;
                                          Integrated Security=True;
                                          Trusted_Connection=True;
                                          TrustServerCertificate=True;");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ShoesDbContext).Assembly);

            foreach (var fk in modelBuilder.Model
                                           .GetEntityTypes()
                                           .SelectMany(e => e.GetForeignKeys()))
            {
                fk.DeleteBehavior = DeleteBehavior.Restrict;
            }
        }
    }
}
