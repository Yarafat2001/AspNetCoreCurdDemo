using AspNetCoreCurdDemo.Models;
using Microsoft.EntityFrameworkCore;

namespace AspNetCoreCurdDemo.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Add configurations if needed later
            // modelBuilder.Entity<Student>().Property(s => s.Name).IsRequired();
        }
    }
}
