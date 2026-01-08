using Microsoft.EntityFrameworkCore;
using Supermarket.Application.Common.Interface;
using Supermarket.Domain.Entities;

namespace Supermarket.Infrastructure.Context
{
    public class SupermarketContext : DbContext, ISupermarketContext
    {
        public SupermarketContext(DbContextOptions<SupermarketContext> options)
            : base(options)
        {
            // No EnsureCreated() here, migrations will handle database creation
        }

        // Core entities
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }

      

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // =======================
            // UserRole many-to-many
            // =======================
            modelBuilder.Entity<UserRole>()
                .HasKey(ur => new { ur.UserId, ur.RoleId });

            modelBuilder.Entity<UserRole>()
                .HasOne<User>()
                .WithMany(u => u.UserRoles)
                .HasForeignKey(ur => ur.UserId);

            modelBuilder.Entity<UserRole>()
                .HasOne<Role>()
                .WithMany(r => r.UserRoles)
                .HasForeignKey(ur => ur.RoleId);

            // =======================
            // Default values
            // =======================
            modelBuilder.Entity<User>()
                .Property(u => u.Id)
                .HasDefaultValueSql("(newid())");

            modelBuilder.Entity<Role>()
                .Property(r => r.Id)
                .HasDefaultValueSql("(newid())");

            //modelBuilder.Entity<Employee>()
            //    .Property(e => e.Id)
            //    .HasDefaultValueSql("(newid())");

            // =======================
            // Additional configurations
            // =======================
            // You can add other Fluent API configurations here (e.g., relationships, defaults)
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            // Optional: Add audit logging here before saving changes

            return await base.SaveChangesAsync(cancellationToken);
        }
    }
}
