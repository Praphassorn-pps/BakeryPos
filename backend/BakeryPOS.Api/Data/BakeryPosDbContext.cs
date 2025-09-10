using Microsoft.EntityFrameworkCore;
using BakeryPOS.Api.Models;

namespace BakeryPOS.Api.Data
{
    public class BakeryPosDbContext : DbContext
    {
        public BakeryPosDbContext(DbContextOptions<BakeryPosDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Reservation> Reservations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // กำหนด seed ข้อมูล admin user
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Username = "admin",
                    PasswordHash = "password123", // ควรใช้ hash จริงใน production
                    Role = UserRole.Admin,
                    CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new User
                {
                    Id = 2,
                    Username = "praphassorn.c1112@gmail.com",
                    PasswordHash = "password1234", // ควรใช้ hash จริงใน production
                    Role = UserRole.Admin,
                    CreatedAt = new DateTime(2025, 6, 10, 0, 0, 0, DateTimeKind.Utc)
                }
            );
        }
    }
}
