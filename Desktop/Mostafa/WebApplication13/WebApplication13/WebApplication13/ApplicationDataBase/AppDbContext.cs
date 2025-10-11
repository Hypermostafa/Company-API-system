using Microsoft.EntityFrameworkCore;
using WebApplication13.Models;

namespace WebApplication13.ApplicationDataBase
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Contract> Contracts { get; set; }
        public DbSet<Project> Projects { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Department>()
                .HasMany(o => o.Employees)
                .WithOne(o => o.Department)
                .HasForeignKey(o => o.DepartmentId);


            modelBuilder.Entity<Employee>()
                .HasOne(o => o.Contract)
                .WithOne(o => o.Employee)
                .HasForeignKey<Contract>(o => o.EmployeeId);


            modelBuilder.Entity<Employee>()
                .HasMany(o => o.Projects)
                .WithMany(o => o.Employees);


            modelBuilder.Entity<Department>().HasData(
           new Department { id = 1, name = "HR", location = "Giza" },
           new Department { id = 2, name = "IT", location = "Giza" },
           new Department { id = 3, name = "Finance", location = "Giza" },
           new Department { id = 4, name = "R&D", location = "Giza" }
            );


            modelBuilder.Entity<Project>().HasData(
                new Project { id = 1, name = "Corporate Website Relaunch", budget = 150000.00m },
                new Project { id = 2, name = "Mobile App Development", budget = 320000.50m },
                new Project { id = 3, name = "Internal CRM System", budget = 210000.00m },
                new Project { id = 4, name = "Cloud Infrastructure Migration", budget = 550000.00m }
            );
        }

    }
}



