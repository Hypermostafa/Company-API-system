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
           new Department { Id = 1, Name = "HR", Location = "Giza" },
           new Department { Id = 2, Name = "IT", Location = "Giza" },
           new Department { Id = 3, Name = "Finance", Location = "Giza" },
           new Department { Id = 4, Name = "R&D", Location = "Giza" }
            );


            modelBuilder.Entity<Project>().HasData(
                new Project { Id = 1, Name = "Corporate Website Relaunch", Budget = 150000.00m },
                new Project { Id = 2, Name = "Mobile App Development", Budget = 320000.50m },
                new Project { Id = 3, Name = "Internal CRM System", Budget = 210000.00m },
                new Project { Id = 4, Name = "Cloud Infrastructure Migration", Budget = 550000.00m }
            );
        }

    }
}



