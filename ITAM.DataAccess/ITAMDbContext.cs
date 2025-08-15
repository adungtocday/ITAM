using ITAM.Core.Models;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Security;

namespace ITAM.DataAccess
{
    public class ITAMDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        // Các DbSet khác...

        public ITAMDbContext(DbContextOptions<ITAMDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Role>().HasData(
                new Role { RoleId = 1, RoleName = "Admin" },
                new Role { RoleId = 2, RoleName = "IT User" },
                new Role { RoleId = 3, RoleName = "End User" }
            );

            // Cần thêm data cho Permission và các mối quan hệ nhiều-nhiều nếu có.
            // Ví dụ: Role-Permission
        }
    }
}