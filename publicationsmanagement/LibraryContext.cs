using Microsoft.EntityFrameworkCore;
using publicationsmanagement.Models;

namespace publicationsmanagement
{
    public class LibraryContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Publication> Publications { get; set; }
        public DbSet<Borrowing> Borrowings { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Server=(localdb)\\MSSQLLocalDB;Database=LibraryCodeFirstDB;Trusted_Connection=True;",
                    sqlOptions => sqlOptions.EnableRetryOnFailure()
                );
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Primary Key
            modelBuilder.Entity<Publication>().HasKey(p => p.IsbnNumber);

            // Relationships
            modelBuilder.Entity<Borrowing>()
                .HasOne(b => b.User)
                .WithMany(u => u.Borrowings)
                .HasForeignKey(b => b.UserId);

            modelBuilder.Entity<Borrowing>()
                .HasOne(b => b.Publication)
                .WithMany(p => p.Borrowings)
                .HasForeignKey(b => b.IsbnNumber);
        }
    }
}
