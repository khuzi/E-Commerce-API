using E_Commerce.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Infrastructure.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser,ApplicationRole,Guid>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Basket> Baskets { get; set; }
        public DbSet<BasketItem> BasketItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var adminRole = new ApplicationRole
            {
                Id = Guid.Parse("126a1073-633e-4632-8418-477f10e42f9a"), // Example fixed GUID
                Name = "Admin", // I recommend Capitalized for consistency
                NormalizedName = "ADMIN",
            };

            var customerRole = new ApplicationRole
            {
                Id = Guid.Parse("9826d15b-2401-447a-8533-3392434e3a4e"), // Example fixed GUID
                Name = "Customer",
                NormalizedName = "CUSTOMER",
            };

            modelBuilder.Entity<ApplicationRole>().HasData(adminRole, customerRole);
            
            modelBuilder.Entity<Basket>()
                .HasMany(B => B.Items)
                .WithOne(i => i.Basket)
                .HasForeignKey(i => i.BasketId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Order>().OwnsOne(o => o.ShippingAddress);

        }
    }
}
