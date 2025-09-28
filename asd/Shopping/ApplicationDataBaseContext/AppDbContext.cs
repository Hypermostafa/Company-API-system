using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Shopping.Models;

namespace Shopping.ApplicationDataBaseContext
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Models.Customer> Customers { get; set; }

        public DbSet<Models.CustomerProfile> CustomerProfiles { get; set; }

        public DbSet<Models.Order> Orders { get; set; }

        public DbSet<Models.Product> Products { get; set; }

        public DbSet<Models.Category> Categories { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Customer>()
            .HasOne(o => o.CustomerProfile)
            .WithOne(o => o.Customer)
            .HasForeignKey<CustomerProfile>(o => o.CustomerId);

            modelBuilder.Entity<Customer>()
            .HasMany<Order>(o => o.Orders)
            .WithOne(o => o.Customer)
            .HasForeignKey(o => o.CustomerId);

            modelBuilder.Entity<Order>()
            .HasMany(o => o.Products)
            .WithMany(o => o.Orders);

            modelBuilder.Entity<Category>()
            .HasMany(o => o.Products)
            .WithOne(o => o.Category)
            .HasForeignKey(o => o.CategoryId);
        }

    }
}