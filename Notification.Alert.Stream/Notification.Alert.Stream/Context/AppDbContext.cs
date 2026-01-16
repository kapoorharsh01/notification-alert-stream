using Microsoft.EntityFrameworkCore;
using Notification.Alert.Stream.Models;

namespace Notification.Alert.Stream.Context
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }
        public DbSet<User> AllUsers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
            modelBuilder.Entity<User>().HasData(
            new User { Id = 1, Email = "harsh@gmail.com", Password = "harsh@123" },
            new User { Id = 2, Email = "admin@test.com", Password = "admin@123" },
            new User { Id = 3, Email = "ben@test.com", Password = "ben@123" },
            new User { Id = 4, Email = "jack@test.com", Password = "jack@456" },
            new User { Id = 5, Email = "max@test.com", Password = "max@789" }
            );
        }
    }
}
